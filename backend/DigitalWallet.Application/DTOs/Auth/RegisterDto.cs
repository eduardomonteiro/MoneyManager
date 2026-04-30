using System.ComponentModel.DataAnnotations;

namespace DigitalWallet.Application.DTOs.Auth;

public class RegisterDto
{
    [Required] public string FirstName { get; set; } = string.Empty;
    [Required] public string LastName { get; set; } = string.Empty;
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
    public string PrimaryCurrency { get; set; } = "USD";
    public string PreferredLanguage { get; set; } = "en";
    [Required] public string TurnstileToken { get; set; } = string.Empty;
}
