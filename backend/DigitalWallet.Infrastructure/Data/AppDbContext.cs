using DigitalWallet.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DigitalWallet.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<MiniWallet> MiniWallets => Set<MiniWallet>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<MonthlyCycle> MonthlyCycles => Set<MonthlyCycle>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(e => {
            e.Property(u => u.PrimaryCurrency).HasConversion<string>();
            e.Property(u => u.PreferredLanguage).HasConversion<string>();
        });

        builder.Entity<MiniWallet>(e => {
            e.HasKey(w => w.Id);
            e.Property(w => w.Currency).HasConversion<string>();
            e.HasOne(w => w.User).WithMany(u => u.MiniWallets).HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Transaction>(e => {
            e.HasKey(t => t.Id);
            e.Property(t => t.Type).HasConversion<string>();
            e.Property(t => t.Currency).HasConversion<string>();
            e.Property(t => t.Status).HasConversion<string>();
            e.Property(t => t.Amount).HasColumnType("decimal(18,4)");
            e.HasOne(t => t.MiniWallet).WithMany(w => w.Transactions).HasForeignKey(t => t.MiniWalletId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.MonthlyCycle).WithMany(c => c.Transactions).HasForeignKey(t => t.MonthlyCycleId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Investment>(e => {
            e.HasKey(i => i.Id);
            e.Property(i => i.Type).HasConversion<string>();
            e.Property(i => i.Currency).HasConversion<string>();
            e.Property(i => i.Amount).HasColumnType("decimal(18,4)");
            e.HasOne(i => i.MiniWallet).WithMany(w => w.Investments).HasForeignKey(i => i.MiniWalletId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Income>(e => {
            e.HasKey(i => i.Id);
            e.Property(i => i.Currency).HasConversion<string>();
            e.Property(i => i.Amount).HasColumnType("decimal(18,4)");
            e.HasOne(i => i.MiniWallet).WithMany(w => w.Incomes).HasForeignKey(i => i.MiniWalletId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(i => i.MonthlyCycle).WithMany(c => c.Incomes).HasForeignKey(i => i.MonthlyCycleId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<MonthlyCycle>(e => {
            e.HasKey(c => c.Id);
            e.HasIndex(c => new { c.MiniWalletId, c.Year, c.Month }).IsUnique();
            e.HasOne(c => c.MiniWallet).WithMany(w => w.MonthlyCycles).HasForeignKey(c => c.MiniWalletId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RefreshToken>(e => {
            e.HasKey(r => r.Id);
            e.HasIndex(r => r.Token).IsUnique();
            e.HasOne(r => r.User).WithMany(u => u.RefreshTokens).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
