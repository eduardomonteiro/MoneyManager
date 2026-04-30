using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Income;

public class CreateIncomeDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public string Currency { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }
    public int? DayOfMonth { get; set; }
    [Required] public Guid MiniWalletId { get; set; }
}
