using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class TariffCategoryConfiguration : IEntityTypeConfiguration<TariffCategory>
{
    public void Configure(EntityTypeBuilder<TariffCategory> builder)
    {
        #region Basic Configuration
        builder.HasKey(t => t.Id);
        builder.ToTable("TariffCategories");
        #endregion

        #region Property Configurations
        builder.Property(t => t.TariffCode).IsRequired().HasMaxLength(20);
        builder.Property(t => t.Description).IsRequired().HasMaxLength(150);
        builder.Property(t => t.TariffPercentage).HasColumnType("decimal(18,4)");
        builder.Property(t => t.SelectiveTaxPercentage).HasColumnType("decimal(18,4)");
        builder.HasIndex(t => t.TariffCode).IsUnique();
        #endregion

        #region Relationships
        builder.HasMany(t => t.Products)
            .WithOne(p => p.TariffCategory)
            .HasForeignKey(p => p.TariffCategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}