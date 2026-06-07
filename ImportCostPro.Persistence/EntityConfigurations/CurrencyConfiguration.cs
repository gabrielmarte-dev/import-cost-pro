using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        #region Basic Configuration
        builder.HasKey(c => c.Id);
        builder.ToTable("Currencies");
        #endregion

        #region Property Configurations
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.IsoCode).IsRequired().HasMaxLength(3);
        builder.Property(c => c.Symbol).IsRequired().HasMaxLength(10);
        builder.HasIndex(c => c.IsoCode).IsUnique();
        #endregion

        #region Relationships
        builder.HasMany(c => c.Suppliers)
            .WithOne(s => s.Currency)
            .HasForeignKey(s => s.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.SourceExchangeRates)
            .WithOne(e => e.SourceCurrency)
            .HasForeignKey(e => e.SourceCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.TargetExchangeRates)
            .WithOne(e => e.TargetCurrency)
            .HasForeignKey(e => e.TargetCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ImportOrders)
            .WithOne(i => i.Currency)
            .HasForeignKey(i => i.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ImportExpenses)
            .WithOne(o => o.Currency)
            .HasForeignKey(o => o.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.CalculationResults)
            .WithOne(cr => cr.LocalCurrency)
            .HasForeignKey(cr => cr.LocalCurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}
