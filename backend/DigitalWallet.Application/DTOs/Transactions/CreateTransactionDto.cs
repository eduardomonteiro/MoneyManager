using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Transactions;

public class CreateTransactionDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public string Type { get; set; } = string.Empty;
    [Required] public string Currency { get; set; } = string.Empty;
    public int? ChargeDayOfMonth { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsAutomaticPayment { get; set; }
    public int? TotalInstallments { get; set; }
    [Required] public Guid MiniWalletId { get; set; }
}
