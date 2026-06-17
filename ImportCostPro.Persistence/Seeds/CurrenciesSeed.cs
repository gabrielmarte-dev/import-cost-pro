using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class CurrenciesSeed
{
    public static void Seed(EntityTypeBuilder<Currency> builder)
    {
        builder.HasData(
            new Currency { Id = 1, Name = "Peso Dominicano", IsoCode = "DOP", Symbol = "RD$", IsLocalCurrency = true, IsActive = true },
            new Currency { Id = 2, Name = "Dólar Estadounidense", IsoCode = "USD", Symbol = "$", IsLocalCurrency = false, IsActive = true },
            new Currency { Id = 3, Name = "Euro", IsoCode = "EUR", Symbol = "€", IsLocalCurrency = false, IsActive = true },
            new Currency { Id = 4, Name = "Yen Japonés", IsoCode = "JPY", Symbol = "¥", IsLocalCurrency = false, IsActive = true }
        );
    }
}
