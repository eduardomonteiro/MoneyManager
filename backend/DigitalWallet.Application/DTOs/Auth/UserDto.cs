namespace DigitalWallet.Application.DTOs.Auth;

public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PrimaryCurrency { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = string.Empty;
    public int IncomeDayOfMonth { get; set; }
    public bool MigrateOneTimeExpenses { get; set; }
}
