using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Wallets;

public class CreateMiniWalletDto
{
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string Currency { get; set; } = string.Empty;
}
