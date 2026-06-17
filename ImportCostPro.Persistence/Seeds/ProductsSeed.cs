using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class ProductsSeed
{
    public static void Seed(EntityTypeBuilder<Product> builder)
    {
        builder.HasData(
            new Product
            {
                Id = 1,
                Name = "Laptop Dell Latitude 7440",
                ReferenceCode = "LAP-7440",
                DefaultOriginCountryId = 3,
                TariffCategoryId = 1,
                UnitWeight = 1.8m,
                Length = 32m,
                Width = 22m,
                Height = 2m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Laptop empresarial Dell Core i7",
                IsActive = true
            },
            new Product
            {
                Id = 2,
                Name = "Monitor Samsung 27",
                ReferenceCode = "MON-27-SAM",
                DefaultOriginCountryId = 3,
                TariffCategoryId = 2,
                UnitWeight = 4.5m,
                Length = 61m,
                Width = 18m,
                Height = 45m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Monitor LED Samsung Full HD",
                IsActive = true
            },
            new Product
            {
                Id = 3,
                Name = "iPhone 15 Pro",
                ReferenceCode = "IPH15PRO",
                DefaultOriginCountryId = 3,
                TariffCategoryId = 3,
                UnitWeight = 0.2m,
                Length = 15m,
                Width = 7m,
                Height = 1m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Smartphone Apple iPhone",
                IsActive = true
            },
            new Product
            {
                Id = 4,
                Name = "Servidor HP ProLiant",
                ReferenceCode = "HPSRV01",
                DefaultOriginCountryId = 2,
                TariffCategoryId = 4,
                UnitWeight = 18m,
                Length = 70m,
                Width = 48m,
                Height = 9m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Servidor empresarial HP",
                IsActive = true
            },
            new Product
            {
                Id = 5,
                Name = "Motor Industrial Bosch",
                ReferenceCode = "BOSCH-MTR",
                DefaultOriginCountryId = 5,
                TariffCategoryId = 5,
                UnitWeight = 40m,
                Length = 65m,
                Width = 40m,
                Height = 35m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Motor industrial alemán",
                IsActive = true
            },
            new Product
            {
                Id = 6,
                Name = "Escritorio Ejecutivo",
                ReferenceCode = "DESK-EXEC",
                DefaultOriginCountryId = 5,
                TariffCategoryId = 6,
                UnitWeight = 28m,
                Length = 140m,
                Width = 70m,
                Height = 75m,
                UnitOfMeasure = UnitOfMeasure.Unit,
                Description = "Escritorio de oficina premium",
                IsActive = true
            }
        );
    }
}