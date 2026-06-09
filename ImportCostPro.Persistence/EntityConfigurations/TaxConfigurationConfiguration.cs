using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class TaxConfigurationConfiguration : IEntityTypeConfiguration<TaxConfiguration>
{
    public void Configure(EntityTypeBuilder<TaxConfiguration> builder)
    {
        #region Basic Configuration
        builder.HasKey(t => t.Id);
        builder.ToTable("TaxConfigurations");
        #endregion

        #region Property Configurations
        builder.Property(t => t.GeneralITBISPercentage).HasColumnType("decimal(18,4)");
        builder.Property(t => t.CustomsServiceRatePercentage).HasColumnType("decimal(18,4)");
        #endregion
    }
}