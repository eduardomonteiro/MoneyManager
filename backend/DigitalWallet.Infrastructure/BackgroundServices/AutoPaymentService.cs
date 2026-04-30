using DigitalWallet.Domain.Enums;
using DigitalWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DigitalWallet.Infrastructure.BackgroundServices;

public class AutoPaymentService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AutoPaymentService> _logger;
    private DateTime _lastRun = DateTime.MinValue;

    public AutoPaymentService(IServiceScopeFactory scopeFactory, ILogger<AutoPaymentService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            if (now.Hour == 17 && now.Date != _lastRun.Date)
            {
                _lastRun = now;
                await ProcessAutoPaymentsAsync();
            }
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }

    private async Task ProcessAutoPaymentsAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var today = DateTime.UtcNow.Day;

        var autoPay = await db.Transactions
            .Where(t => t.IsAutomaticPayment && t.Status == PaymentStatus.Pending && t.ChargeDayOfMonth == today)
            .ToListAsync();

        foreach (var tx in autoPay) { tx.Status = PaymentStatus.Paid; tx.PaidAt = DateTime.UtcNow; }
        if (autoPay.Count > 0) { await db.SaveChangesAsync(); _logger.LogInformation("Auto-paid {Count} transactions", autoPay.Count); }

        var overdue = await db.Transactions
            .Where(t => !t.IsAutomaticPayment && t.Status == PaymentStatus.Pending && t.ChargeDayOfMonth < today)
            .ToListAsync();

        foreach (var tx in overdue) tx.Status = PaymentStatus.Overdue;
        if (overdue.Count > 0) await db.SaveChangesAsync();
    }
}
