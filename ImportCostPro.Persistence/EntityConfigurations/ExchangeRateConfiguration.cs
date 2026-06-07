using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
{
    public void Configure(EntityTypeBuilder<ExchangeRate> builder)
    {
        #region Basic Configuration
        builder.HasKey(e => e.Id);
        builder.ToTable("ExchangeRates");
        #endregion

        #region Property Configurations
        builder.Property(e => e.RateValue).HasColumnType("decimal(18,6)");
        builder.Property(e => e.IsUsedInCalculation).HasDefaultValue(false);
        #endregion
    }
}