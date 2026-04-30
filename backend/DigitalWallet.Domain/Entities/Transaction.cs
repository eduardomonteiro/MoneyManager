using DigitalWallet.Domain.Enums;

namespace DigitalWallet.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public CurrencyCode Currency { get; set; }
    public int? ChargeDayOfMonth { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsAutomaticPayment { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public int? TotalInstallments { get; set; }
    public int? CurrentInstallment { get; set; }
    public DateTime? PaidAt { get; set; }
    public Guid MiniWalletId { get; set; }
    public MiniWallet MiniWallet { get; set; } = null!;
    public Guid? MonthlyCycleId { get; set; }
    public MonthlyCycle? MonthlyCycle { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
