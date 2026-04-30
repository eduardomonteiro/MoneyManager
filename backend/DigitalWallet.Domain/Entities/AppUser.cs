using Microsoft.AspNetCore.Identity;
using DigitalWallet.Domain.Enums;

namespace DigitalWallet.Domain.Entities;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public CurrencyCode PrimaryCurrency { get; set; } = CurrencyCode.USD;
    public AppLanguage PreferredLanguage { get; set; } = AppLanguage.en;
    public int IncomeDayOfMonth { get; set; } = 1;
    public bool MigrateOneTimeExpenses { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MiniWallet> MiniWallets { get; set; } = new List<MiniWallet>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
