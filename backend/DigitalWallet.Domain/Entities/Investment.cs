using DigitalWallet.Domain.Enums;

namespace DigitalWallet.Domain.Entities;

public class Investment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public InvestmentType Type { get; set; }
    public string? CustomTypeName { get; set; }
    public decimal Amount { get; set; }
    public CurrencyCode Currency { get; set; }
    public Guid MiniWalletId { get; set; }
    public MiniWallet MiniWallet { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
