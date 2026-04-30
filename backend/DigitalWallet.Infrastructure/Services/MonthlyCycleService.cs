using DigitalWallet.Domain.Entities;
using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Services;

public class MonthlyCycleService
{
    private readonly AppDbContext _db;

    public MonthlyCycleService(AppDbContext db) => _db = db;

    public async Task<MonthlyCycle> GetOrCreateCurrentCycleAsync(Guid miniWalletId)
    {
        var now = DateTime.UtcNow;
        var cycle = await _db.MonthlyCycles.FirstOrDefaultAsync(
            c => c.MiniWalletId == miniWalletId && c.Year == now.Year && c.Month == now.Month && !c.IsClosed);

        if (cycle != null) return cycle;

        cycle = new MonthlyCycle { MiniWalletId = miniWalletId, Year = now.Year, Month = now.Month };
        _db.MonthlyCycles.Add(cycle);
        await _db.SaveChangesAsync();
        return cycle;
    }

    public async Task CloseCycleAsync(Guid miniWalletId, bool migrateOneTime)
    {
        var now = DateTime.UtcNow;
        var cycle = await _db.MonthlyCycles
            .Include(c => c.Transactions)
            .Include(c => c.Incomes)
            .FirstOrDefaultAsync(c => c.MiniWalletId == miniWalletId
                && c.Year == now.Year && c.Month == now.Month && !c.IsClosed);

        if (cycle == null) return;

        cycle.IsClosed = true;
        cycle.ClosedAt = DateTime.UtcNow;

        var nextMonth = now.Month == 12 ? 1 : now.Month + 1;
        var nextYear  = now.Month == 12 ? now.Year + 1 : now.Year;

        var nextCycle = new MonthlyCycle { MiniWalletId = miniWalletId, Year = nextYear, Month = nextMonth };
        _db.MonthlyCycles.Add(nextCycle);
        await _db.SaveChangesAsync();

        // Recurring transactions
        foreach (var tx in cycle.Transactions.Where(t => t.IsRecurring))
        {
            _db.Transactions.Add(new Transaction
            {
                Name = tx.Name, Amount = tx.Amount, Type = tx.Type,
                Currency = tx.Currency, ChargeDayOfMonth = tx.ChargeDayOfMonth,
                IsRecurring = true, IsAutomaticPayment = tx.IsAutomaticPayment,
                MiniWalletId = tx.MiniWalletId, MonthlyCycleId = nextCycle.Id,
                Status = PaymentStatus.Pending
            });
        }

        // One-time pending migration
        if (migrateOneTime)
        {
            foreach (var tx in cycle.Transactions.Where(t =>
                !t.IsRecurring && t.Status == PaymentStatus.Pending && t.TotalInstallments == null))
                tx.MonthlyCycleId = nextCycle.Id;
        }

        // Installments continuation
        foreach (var tx in cycle.Transactions.Where(t =>
            t.TotalInstallments.HasValue && t.CurrentInstallment < t.TotalInstallments))
        {
            _db.Transactions.Add(new Transaction
            {
                Name = tx.Name, Amount = tx.Amount, Type = tx.Type,
                Currency = tx.Currency, ChargeDayOfMonth = tx.ChargeDayOfMonth,
                IsRecurring = false, IsAutomaticPayment = tx.IsAutomaticPayment,
                MiniWalletId = tx.MiniWalletId, MonthlyCycleId = nextCycle.Id,
                TotalInstallments = tx.TotalInstallments,
                CurrentInstallment = (tx.CurrentInstallment ?? 1) + 1,
                Status = PaymentStatus.Pending
            });
        }

        // Recurring incomes
        foreach (var inc in cycle.Incomes.Where(i => i.IsRecurring))
        {
            _db.Incomes.Add(new Income
            {
                Name = inc.Name, Amount = inc.Amount, Currency = inc.Currency,
                IsRecurring = true, DayOfMonth = inc.DayOfMonth,
                MiniWalletId = inc.MiniWalletId, MonthlyCycleId = nextCycle.Id
            });
        }

        await _db.SaveChangesAsync();
    }
}
