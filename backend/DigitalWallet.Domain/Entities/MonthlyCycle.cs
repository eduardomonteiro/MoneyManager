namespace DigitalWallet.Domain.Entities;

public class MonthlyCycle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Year { get; set; }
    public int Month { get; set; }
    public bool IsClosed { get; set; } = false;
    public DateTime? ClosedAt { get; set; }
    public Guid MiniWalletId { get; set; }
    public MiniWallet MiniWallet { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    public ICollection<Income> Incomes { get; set; } = new List<Income>();
}
