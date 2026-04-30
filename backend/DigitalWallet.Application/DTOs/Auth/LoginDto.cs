using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Auth;

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
    [Required] public string TurnstileToken { get; set; } = string.Empty;
}
