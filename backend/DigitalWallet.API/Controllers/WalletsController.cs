using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Wallets;
using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/wallets"), Authorize]
public class WalletsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly CurrencyExchangeService _fx;

    public WalletsController(AppDbContext db, CurrencyExchangeService fx) { _db = db; _fx = fx; }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var user = await _db.Users.FindAsync(UserId);
        if (user == null) return NotFound();

        var wallets = await _db.MiniWallets
            .Include(w => w.Transactions)
            .Include(w => w.Investments)
            .Include(w => w.Incomes)
            .Where(w => w.UserId == UserId)
            .ToListAsync();

        var primary = user.PrimaryCurrency.ToString();
        decimal totalIncome = 0, totalExpenses = 0, totalInvestments = 0;
        var dtos = new List<MiniWalletDto>();

        foreach (var w in wallets)
        {
            var cur = w.Currency.ToString();
            var wIncome = w.Incomes.Sum(i => i.Amount);
            var wExpenses = w.Transactions.Where(t => t.Type == TransactionType.Debit).Sum(t => t.Amount);
            var wInvest = w.Investments.Sum(i => i.Amount);

            totalIncome += await _fx.ConvertAsync(wIncome, cur, primary);
            totalExpenses += await _fx.ConvertAsync(wExpenses, cur, primary);
            totalInvestments += await _fx.ConvertAsync(wInvest, cur, primary);

            dtos.Add(new MiniWalletDto
            {
                Id = w.Id, Name = w.Name, Currency = cur,
                TotalIncome = wIncome, TotalExpenses = wExpenses, TotalInvestments = wInvest,
                Balance = wIncome - wExpenses - wInvest
            });
        }

        return Ok(ApiResponse<WalletSummaryDto>.Ok(new WalletSummaryDto
        {
            PrimaryCurrency = primary,
            TotalIncomeConverted = totalIncome,
            TotalExpensesConverted = totalExpenses,
            TotalInvestmentsConverted = totalInvestments,
            NetBalanceConverted = totalIncome - totalExpenses - totalInvestments,
            MiniWallets = dtos
        }));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var wallets = await _db.MiniWallets.Where(w => w.UserId == UserId)
            .Select(w => new MiniWalletDto { Id = w.Id, Name = w.Name, Currency = w.Currency.ToString() })
            .ToListAsync();
        return Ok(ApiResponse<List<MiniWalletDto>>.Ok(wallets));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMiniWalletDto dto)
    {
        if (!Enum.TryParse<CurrencyCode>(dto.Currency, out var currency))
            return BadRequest(ApiResponse<string>.Fail("Invalid currency."));

        var wallet = new MiniWallet { Name = dto.Name, Currency = currency, UserId = UserId };
        _db.MiniWallets.Add(wallet);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<MiniWalletDto>.Ok(new MiniWalletDto { Id = wallet.Id, Name = wallet.Name, Currency = currency.ToString() }));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var wallet = await _db.MiniWallets.FirstOrDefaultAsync(w => w.Id == id && w.UserId == UserId);
        if (wallet == null) return NotFound();
        _db.MiniWallets.Remove(wallet);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok("Wallet deleted."));
    }
}
