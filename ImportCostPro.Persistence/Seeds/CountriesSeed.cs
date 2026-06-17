using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class CountriesSeed
{
    public static void Seed(EntityTypeBuilder<Country> builder)
    {
        builder.HasData(
            new Country { Id = 1, Name = "República Dominicana", IsoCode = "DO", IsActive = true },
            new Country { Id = 2, Name = "Estados Unidos", IsoCode = "US", IsActive = true },
            new Country { Id = 3, Name = "China", IsoCode = "CN", IsActive = true },
            new Country { Id = 4, Name = "Japón", IsoCode = "JP", IsActive = true },
            new Country { Id = 5, Name = "Alemania", IsoCode = "DE", IsActive = true }
        );
    }
}
