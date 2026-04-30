namespace DigitalWallet.Application.DTOs.Users;

public class UpdateUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PrimaryCurrency { get; set; }
    public string? PreferredLanguage { get; set; }
    public int? IncomeDayOfMonth { get; set; }
    public bool? MigrateOneTimeExpenses { get; set; }
}
