using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Investments;

public class CreateInvestmentDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string Type { get; set; } = string.Empty;
    public string? CustomTypeName { get; set; }
    [Required, Range(0.01, double.MaxValue)] public decimal Amount { get; set; }
    [Required] public string Currency { get; set; } = string.Empty;
    [Required] public Guid MiniWalletId { get; set; }
}
