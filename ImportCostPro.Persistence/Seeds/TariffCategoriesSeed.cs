using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class TariffCategoriesSeed
{
    public static void Seed(EntityTypeBuilder<TariffCategory> builder)
    {
        builder.HasData(
            new TariffCategory
            {
                Id = 1,
                TariffCode = "8471.30.00",
                Description = "Laptops y equipos informáticos",
                TariffPercentage = 10m,
                AppliesITBIS = true,
                AppliesSelectiveTax = false,
                SelectiveTaxPercentage = 0m,
                IsActive = true
            },
            new TariffCategory
            {
                Id = 2,
                TariffCode = "8528.52.00",
                Description = "Monitores y pantallas LED",
                TariffPercentage = 12m,
                AppliesITBIS = true,
                AppliesSelectiveTax = false,
                SelectiveTaxPercentage = 0m,
                IsActive = true
            },
            new TariffCategory
            {
                Id = 3,
                TariffCode = "8517.13.00",
                Description = "Smartphones y teléfonos móviles",
                TariffPercentage = 15m,
                AppliesITBIS = true,
                AppliesSelectiveTax = false,
                SelectiveTaxPercentage = 0m,
                IsActive = true
            },
            new TariffCategory
            {
                Id = 4,
                TariffCode = "8471.50.00",
                Description = "Servidores empresariales",
                TariffPercentage = 8m,
                AppliesITBIS = true,
                AppliesSelectiveTax = false,
                SelectiveTaxPercentage = 0m,
                IsActive = true
            },
            new TariffCategory
            {
                Id = 5,
                TariffCode = "8501.52.00",
                Description = "Motores eléctricos industriales",
                TariffPercentage = 20m,
                AppliesITBIS = true,
                AppliesSelectiveTax = true,
                SelectiveTaxPercentage = 5m,
                IsActive = true
            },
            new TariffCategory
            {
                Id = 6,
                TariffCode = "9403.30.00",
                Description = "Muebles de oficina",
                TariffPercentage = 18m,
                AppliesITBIS = true,
                AppliesSelectiveTax = false,
                SelectiveTaxPercentage = 0m,
                IsActive = true
            }
        );

    }
}
