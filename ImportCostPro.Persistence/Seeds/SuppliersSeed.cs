using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class SuppliersSeed
{
    public static void Seed(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasData(
            new Supplier
            {
                Id = 1,
                Name = "Tech Solutions Inc.",
                CountryId = 2,
                CurrencyId = 2,
                Email = "sales@techsolutions.us",
                Phone = "+1-800-555-0199",
                IsActive = true
            },
            new Supplier
            {
                Id = 2,
                Name = "Shenzhen Electronics",
                CountryId = 3,
                CurrencyId = 2,
                Email = "export@sz-electronics.cn",
                Phone = "+86-755-12345678",
                IsActive = true
            },
            new Supplier
            {
                Id = 3,
                Name = "Tokyo Components Ltd.",
                CountryId = 4,
                CurrencyId = 4,
                Email = "sales@tokyocomponents.jp",
                Phone = "+81-3-99887766",
                IsActive = true
            },
            new Supplier
            {
                Id = 4,
                Name = "Bosch Industrial GmbH",
                CountryId = 5,
                CurrencyId = 3,
                Email = "industrial@bosch.de",
                Phone = "+49-89-44556677",
                IsActive = true
            }
        );
    }
}
