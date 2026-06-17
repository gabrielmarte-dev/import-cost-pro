using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class TaxConfigurationsSeed
{
    public static void Seed(EntityTypeBuilder<TaxConfiguration> builder)
    {
        builder.HasData(
            new TaxConfiguration
            {
                Id = 1,
                GeneralITBISPercentage = 18m,
                CustomsServiceRatePercentage = 2m
            }
        );
    }
}
