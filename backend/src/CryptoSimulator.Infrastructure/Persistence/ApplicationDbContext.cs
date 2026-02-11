using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CryptoSimulator.Domain.Aggregates;

namespace CryptoSimulator.Infrastructure.Persistence;

/// <summary>
/// Application database context with Identity support.
/// </summary>
public sealed class ApplicationDbContext : IdentityDbContext<User>
{
    /// <summary>
    /// User watchlist items with price alerts.
    /// </summary>
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();

    /// <summary>
    /// Refresh tokens for JWT authentication.
    /// </summary>
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    /// <summary>
    /// Price history for analytics.
    /// </summary>
    public DbSet<PriceHistoryEntity> PriceHistory => Set<PriceHistoryEntity>();

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // Call base for Identity configuration

        // Apply all configurations from this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Configure WatchlistItem
        builder.Entity<WatchlistItem>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.CoinId).HasMaxLength(20).IsRequired();
            entity.Property(w => w.TargetPrice).HasPrecision(18, 8);
            entity.Property(w => w.Condition).HasConversion<string>().HasMaxLength(10);
            
            entity.HasIndex(w => new { w.CoinId, w.IsActive })
                  .HasDatabaseName("IX_WatchlistItems_CoinId_IsActive");
            
            entity.HasOne(w => w.User)
                  .WithMany(u => u.WatchlistItems)
                  .HasForeignKey(w => w.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure RefreshToken
        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.TokenHash).HasMaxLength(256).IsRequired();
            
            entity.HasIndex(r => r.TokenHash)
                  .IsUnique()
                  .HasDatabaseName("IX_RefreshTokens_TokenHash");
            
            entity.HasIndex(r => new { r.UserId, r.RevokedAt })
                  .HasDatabaseName("IX_RefreshTokens_UserId_RevokedAt");
            
            entity.HasOne(r => r.User)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure PriceHistoryEntity
        builder.Entity<PriceHistoryEntity>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Symbol).HasMaxLength(20).IsRequired();
            entity.Property(p => p.Price).HasPrecision(18, 8);
            
            entity.HasIndex(p => new { p.Symbol, p.Timestamp })
                  .HasDatabaseName("IX_PriceHistory_Symbol_Timestamp");
        });

        // Configure User extensions
        builder.Entity<User>(entity =>
        {
            entity.Property(u => u.DisplayName).HasMaxLength(100);
        });
    }
}
