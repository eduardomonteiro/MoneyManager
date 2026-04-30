using DigitalWallet.Domain.Enums;

namespace DigitalWallet.Domain.Entities;

public class MiniWallet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public CurrencyCode Currency { get; set; }
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Investment> Investments { get; set; } = new List<Investment>();
    public ICollection<Income> Incomes { get; set; } = new List<Income>();
    public ICollection<MonthlyCycle> MonthlyCycles { get; set; } = new List<MonthlyCycle>();
}
