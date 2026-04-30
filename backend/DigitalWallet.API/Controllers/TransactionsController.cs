using System.Security.Claims;
using DigitalWallet.Application.Common;
using DigitalWallet.Application.DTOs.Transactions;
using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using DigitalWallet.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.API.Controllers;

[ApiController, Route("api/transactions"), Authorize]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MonthlyCycleService _cycleService;

    public TransactionsController(AppDbContext db, MonthlyCycleService cs) { _db = db; _cycleService = cs; }
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!;

    [HttpGet]
    public async Task<IActionResult> GetCurrent()
    {
        var now = DateTime.UtcNow;
        var txs = await _db.Transactions
            .Include(t => t.MiniWallet)
            .Where(t => t.MiniWallet.UserId == UserId)
            .Where(t => t.MonthlyCycle == null ||
                (t.MonthlyCycle.Year == now.Year && t.MonthlyCycle.Month == now.Month))
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TransactionDto
            {
                Id = t.Id, Name = t.Name, Amount = t.Amount,
                Type = t.Type.ToString(), Currency = t.Currency.ToString(),
                ChargeDayOfMonth = t.ChargeDayOfMonth, IsRecurring = t.IsRecurring,
                IsAutomaticPayment = t.IsAutomaticPayment, Status = t.Status.ToString(),
                TotalInstallments = t.TotalInstallments, CurrentInstallment = t.CurrentInstallment,
                PaidAt = t.PaidAt, CreatedAt = t.CreatedAt
            }).ToListAsync();

        return Ok(ApiResponse<List<TransactionDto>>.Ok(txs));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
    {
        var wallet = await _db.MiniWallets.FirstOrDefaultAsync(w => w.Id == dto.MiniWalletId && w.UserId == UserId);
        if (wallet == null) return NotFound(ApiResponse<string>.Fail("Wallet not found."));

        if (!Enum.TryParse<TransactionType>(dto.Type, out var type))
            return BadRequest(ApiResponse<string>.Fail("Invalid transaction type."));
        if (!Enum.TryParse<CurrencyCode>(dto.Currency, out var currency))
            return BadRequest(ApiResponse<string>.Fail("Invalid currency."));

        var cycle = await _cycleService.GetOrCreateCurrentCycleAsync(wallet.Id);

        var tx = new Transaction
        {
            Name = dto.Name, Amount = dto.Amount, Type = type, Currency = currency,
            ChargeDayOfMonth = dto.ChargeDayOfMonth, IsRecurring = dto.IsRecurring,
            IsAutomaticPayment = dto.IsAutomaticPayment, TotalInstallments = dto.TotalInstallments,
            CurrentInstallment = dto.TotalInstallments.HasValue ? 1 : null,
            MiniWalletId = wallet.Id, MonthlyCycleId = cycle.Id
        };

        _db.Transactions.Add(tx);
        await _db.SaveChangesAsync();

        return Ok(ApiResponse<TransactionDto>.Ok(new TransactionDto
        {
            Id = tx.Id, Name = tx.Name, Amount = tx.Amount, Type = tx.Type.ToString(),
            Currency = tx.Currency.ToString(), Status = tx.Status.ToString(), CreatedAt = tx.CreatedAt
        }));
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTransactionStatusDto dto)
    {
        var tx = await _db.Transactions.Include(t => t.MiniWallet)
            .FirstOrDefaultAsync(t => t.Id == id && t.MiniWallet.UserId == UserId);
        if (tx == null) return NotFound();

        if (!Enum.TryParse<PaymentStatus>(dto.Status, out var status))
            return BadRequest(ApiResponse<string>.Fail("Invalid status."));

        tx.Status = status;
        if (status == PaymentStatus.Paid) tx.PaidAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok("Status updated."));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var tx = await _db.Transactions.Include(t => t.MiniWallet)
            .FirstOrDefaultAsync(t => t.Id == id && t.MiniWallet.UserId == UserId);
        if (tx == null) return NotFound();
        _db.Transactions.Remove(tx);
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok("Transaction deleted."));
    }
}
