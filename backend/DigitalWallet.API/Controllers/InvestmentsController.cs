using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Investments;
using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/investments"), Authorize]
public class InvestmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public InvestmentsController(AppDbContext db) => _db = db;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await _db.Investments.Include(i => i.MiniWallet)
            .Where(i => i.MiniWallet.UserId == UserId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InvestmentDto
            {
                Id = i.Id, Name = i.Name, Type = i.Type.ToString(),
                CustomTypeName = i.CustomTypeName, Amount = i.Amount,
                Currency = i.Currency.ToString(), CreatedAt = i.CreatedAt
            }).ToListAsync();
        return Ok(ApiResponse<List<InvestmentDto>>.Ok(items));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateInvestmentDto dto)
    {
        var wallet = await _db.MiniWallets.FirstOrDefaultAsync(w => w.Id == dto.MiniWalletId && w.UserId == UserId);
        if (wallet == null) return NotFound(ApiResponse<string>.Fail("Wallet not found."));
        if (!Enum.TryParse<InvestmentType>(dto.Type, out var type))
            return BadRequest(ApiResponse<string>.Fail("Invalid investment type."));
        if (!Enum.TryParse<CurrencyCode>(dto.Currency, out var currency))
            return BadRequest(ApiResponse<string>.Fail("Invalid currency."));

        var inv = new Investment
        {
            Name = dto.Name, Type = type, CustomTypeName = dto.CustomTypeName,
            Amount = dto.Amount, Currency = currency, MiniWalletId = wallet.Id
        };
        _db.Investments.Add(inv);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<InvestmentDto>.Ok(new InvestmentDto
        {
            Id = inv.Id, Name = inv.Name, Type = inv.Type.ToString(),
            Amount = inv.Amount, Currency = inv.Currency.ToString(), CreatedAt = inv.CreatedAt
        }));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var inv = await _db.Investments.Include(i => i.MiniWallet)
            .FirstOrDefaultAsync(i => i.Id == id && i.MiniWallet.UserId == UserId);
        if (inv == null) return NotFound();
        _db.Investments.Remove(inv);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok("Investment deleted."));
    }
}
