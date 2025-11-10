using BitcoinTracker.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace BitcoinTracker.API.Data;

/// <summary>
/// Databázový kontext pro aplikaci Bitcoin Tracker
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<BitcoinPrice> BitcoinPrices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BitcoinPrice>(entity =>
        {
            entity.ToTable("BitcoinPrices");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.PriceBtcEur)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(e => e.ExchangeRateEurCzk)
                .HasColumnType("decimal(18,4)")
                .IsRequired();

            entity.Property(e => e.PriceBtcCzk)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(e => e.Note)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(e => e.Timestamp)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.CreatedAt);
        });
    }
}
