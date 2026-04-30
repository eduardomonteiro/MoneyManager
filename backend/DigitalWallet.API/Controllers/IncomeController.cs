using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Income;
using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/income"), Authorize]
public class IncomeController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MonthlyCycleService _cycleService;
    public IncomeController(AppDbContext db, MonthlyCycleService cs) { _db = db; _cycleService = cs; }
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet]
    public async Task<IActionResult> GetCurrent()
    {
        var now = DateTime.UtcNow;
        var items = await _db.Incomes.Include(i => i.MiniWallet)
            .Where(i => i.MiniWallet.UserId == UserId)
            .Where(i => i.MonthlyCycle == null ||
                (i.MonthlyCycle.Year == now.Year && i.MonthlyCycle.Month == now.Month))
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new IncomeDto
            {
                Id = i.Id, Name = i.Name, Amount = i.Amount,
                Currency = i.Currency.ToString(), IsRecurring = i.IsRecurring,
                DayOfMonth = i.DayOfMonth, CreatedAt = i.CreatedAt
            }).ToListAsync();
        return Ok(ApiResponse<List<IncomeDto>>.Ok(items));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIncomeDto dto)
    {
        var wallet = await _db.MiniWallets.FirstOrDefaultAsync(w => w.Id == dto.MiniWalletId && w.UserId == UserId);
        if (wallet == null) return NotFound(ApiResponse<string>.Fail("Wallet not found."));
        if (!Enum.TryParse<CurrencyCode>(dto.Currency, out var currency))
            return BadRequest(ApiResponse<string>.Fail("Invalid currency."));

        var cycle = await _cycleService.GetOrCreateCurrentCycleAsync(wallet.Id);
        var inc = new Income
        {
            Name = dto.Name, Amount = dto.Amount, Currency = currency,
            IsRecurring = dto.IsRecurring, DayOfMonth = dto.DayOfMonth,
            MiniWalletId = wallet.Id, MonthlyCycleId = cycle.Id
        };
        _db.Incomes.Add(inc);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<IncomeDto>.Ok(new IncomeDto
        {
            Id = inc.Id, Name = inc.Name, Amount = inc.Amount,
            Currency = inc.Currency.ToString(), IsRecurring = inc.IsRecurring,
            DayOfMonth = inc.DayOfMonth, CreatedAt = inc.CreatedAt
        }));
    }
}
