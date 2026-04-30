using DigitalWallet.Domain.Enums;

namespace DigitalWallet.Domain.Entities;

public class Income
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public CurrencyCode Currency { get; set; }
    public bool IsRecurring { get; set; }
    public int? DayOfMonth { get; set; }
    public Guid MiniWalletId { get; set; }
    public MiniWallet MiniWallet { get; set; } = null!;
    public Guid? MonthlyCycleId { get; set; }
    public MonthlyCycle? MonthlyCycle { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
