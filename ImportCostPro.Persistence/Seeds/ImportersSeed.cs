using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class ImportersSeed
{
    public static void Seed(EntityTypeBuilder<Importer> builder)
    {
        builder.HasData(
            new Importer
            {
                Id = 1,
                BusinessName = "Importaciones Globales SRL",
                TaxIdentification = "101-1234567-8",
                CountryId = 1,
                Phone = "809-555-0100",
                Email = "contacto@importglobales.do",
                Address = "Av. Winston Churchill, Santo Domingo",
                IsActive = true
            },
            new Importer
            {
                Id = 2,
                BusinessName = "Atlantic Trade Corporation",
                TaxIdentification = "US-458721369",
                CountryId = 2,
                Phone = "+1-305-555-1101",
                Email = "info@atlantictrade.us",
                Address = "Miami, Florida",
                IsActive = true
            },
            new Importer
            {
                Id = 3,
                BusinessName = "Shenzhen Mega Imports",
                TaxIdentification = "CN-22334455",
                CountryId = 3,
                Phone = "+86-755-99887766",
                Email = "contact@megaimports.cn",
                Address = "Shenzhen, China",
                IsActive = true
            },
            new Importer
            {
                Id = 4,
                BusinessName = "Tokyo Industrial Trading",
                TaxIdentification = "JP-66778899",
                CountryId = 4,
                Phone = "+81-6-22334455",
                Email = "ventas@tokyotrading.jp",
                Address = "Osaka, Japón",
                IsActive = true
            },
            new Importer
            {
                Id = 5,
                BusinessName = "Berlin Auto Parts GmbH",
                TaxIdentification = "DE-88776655",
                CountryId = 5,
                Phone = "+49-30-99887766",
                Email = "info@berlinauto.de",
                Address = "Berlin, Alemania",
                IsActive = true
            }
        );
    }
}
