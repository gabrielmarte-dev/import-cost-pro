using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        #region Basic Configuration
        builder.HasKey(c => c.Id);
        builder.ToTable("Countries");
        #endregion

        #region Property Configurations
        builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
        builder.Property(c => c.IsoCode).IsRequired().HasMaxLength(3);
        builder.HasIndex(c => c.IsoCode).IsUnique();
        #endregion

        #region Relationships
        builder.HasMany(c => c.Importers)
            .WithOne(i => i.Country)
            .HasForeignKey(i => i.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Suppliers)
            .WithOne(s => s.Country)
            .HasForeignKey(s => s.CountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Products)
            .WithOne(p => p.DefaultOriginCountry)
            .HasForeignKey(p => p.DefaultOriginCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ImportOrders)
            .WithOne(i => i.OriginCountry)
            .HasForeignKey(i => i.OriginCountryId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}