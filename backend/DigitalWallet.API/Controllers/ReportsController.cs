using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Reports;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalWallet.Domain.Entities;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/reports"), Authorize]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MonthlyCycleService _cycleService;
    private readonly CurrencyExchangeService _fx;
    private readonly UserManager<AppUser> _userManager;

    public ReportsController(AppDbContext db, MonthlyCycleService cs, CurrencyExchangeService fx, UserManager<AppUser> um)
    { _db = db; _cycleService = cs; _fx = fx; _userManager = um; }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly([FromQuery] int? year, [FromQuery] int? month)
    {
        var now = DateTime.UtcNow;
        var y = year ?? now.Year;
        var m = month ?? now.Month;
        var user = await _userManager.FindByIdAsync(UserId);
        var primary = user!.PrimaryCurrency.ToString();

        var wallets = await _db.MiniWallets.Where(w => w.UserId == UserId).Select(w => w.Id).ToListAsync();

        var txs = await _db.Transactions
            .Include(t => t.MonthlyCycle)
            .Where(t => wallets.Contains(t.MiniWalletId)
                && t.MonthlyCycle != null && t.MonthlyCycle.Year == y && t.MonthlyCycle.Month == m)
            .ToListAsync();

        var incomes = await _db.Incomes
            .Include(i => i.MonthlyCycle)
            .Where(i => wallets.Contains(i.MiniWalletId)
                && i.MonthlyCycle != null && i.MonthlyCycle.Year == y && i.MonthlyCycle.Month == m)
            .ToListAsync();

        var invests = await _db.Investments
            .Where(i => wallets.Contains(i.MiniWalletId))
            .ToListAsync();

        decimal totalIncome = 0, totalExpenses = 0, totalInvestments = 0;
        foreach (var i in incomes) totalIncome += await _fx.ConvertAsync(i.Amount, i.Currency.ToString(), primary);
        foreach (var t in txs.Where(t => t.Type == TransactionType.Debit))
            totalExpenses += await _fx.ConvertAsync(t.Amount, t.Currency.ToString(), primary);
        foreach (var i in invests) totalInvestments += await _fx.ConvertAsync(i.Amount, i.Currency.ToString(), primary);

        var topExpenses = txs.Where(t => t.Type == TransactionType.Debit)
            .OrderByDescending(t => t.Amount).Take(5)
            .Select(t => new TransactionSummaryDto
            {
                Name = t.Name, Amount = t.Amount,
                Currency = t.Currency.ToString(), Type = t.Type.ToString()
            }).ToList();

        return Ok(ApiResponse<MonthlyReportDto>.Ok(new MonthlyReportDto
        {
            Year = y, Month = m, PrimaryCurrency = primary,
            TotalIncome = totalIncome, TotalExpenses = totalExpenses,
            TotalInvestments = totalInvestments,
            Remaining = totalIncome - totalExpenses - totalInvestments,
            TopExpenses = topExpenses
        }));
    }

    [HttpGet("future-months")]
    public async Task<IActionResult> GetFutureMonths()
    {
        var wallets = await _db.MiniWallets.Where(w => w.UserId == UserId).Select(w => w.Id).ToListAsync();
        var installments = await _db.Transactions
            .Where(t => wallets.Contains(t.MiniWalletId)
                && t.TotalInstallments.HasValue
                && t.CurrentInstallment < t.TotalInstallments)
            .ToListAsync();

        var grouped = installments
            .GroupBy(t => new { t.MonthlyCycle?.Year ?? 0, t.MonthlyCycle?.Month ?? 0 })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new FutureMonthDto
            {
                Year = g.Key.Year, Month = g.Key.Month,
                ActiveInstallments = g.Select(t => new InstallmentPreviewDto
                {
                    Name = t.Name, Amount = t.Amount, Currency = t.Currency.ToString(),
                    CurrentInstallment = t.CurrentInstallment ?? 0,
                    TotalInstallments = t.TotalInstallments ?? 0
                }).ToList()
            }).ToList();

        return Ok(ApiResponse<List<FutureMonthDto>>.Ok(grouped));
    }

    [HttpPost("close-cycle")]
    public async Task<IActionResult> CloseCycle()
    {
        var user = await _userManager.FindByIdAsync(UserId);
        var wallets = await _db.MiniWallets.Where(w => w.UserId == UserId).ToListAsync();
        foreach (var w in wallets)
            await _cycleService.CloseCycleAsync(w.Id, user!.MigrateOneTimeExpenses);
        return Ok(ApiResponse<string>.Ok("Cycle closed successfully."));
    }
}
