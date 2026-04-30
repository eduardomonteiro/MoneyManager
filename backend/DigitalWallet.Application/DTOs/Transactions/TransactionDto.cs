namespace DigitalWallet.Application.DTOs.Transactions;

public class TransactionDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public int? ChargeDayOfMonth { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsAutomaticPayment { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? TotalInstallments { get; set; }
    public int? CurrentInstallment { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
