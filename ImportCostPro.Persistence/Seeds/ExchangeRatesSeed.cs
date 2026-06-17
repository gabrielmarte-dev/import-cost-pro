using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class ExchangeRatesSeed
{
    public static void Seed(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.HasData(
            new ExchangeRate
            {
                Id = 1,
                SourceCurrencyId = 2,
                TargetCurrencyId = 1,
                RateValue = 58.50m,
                EffectiveDate = new DateOnly(2026, 5, 31),
                IsActive = true,
                IsUsedInCalculation = true
            },
            new ExchangeRate
            {
                Id = 2,
                SourceCurrencyId = 3,
                TargetCurrencyId = 1,
                RateValue = 65.75m,
                EffectiveDate = new DateOnly(2026, 5, 31),
                IsActive = true,
                IsUsedInCalculation = true
            },
            new ExchangeRate
            {
                Id = 3,
                SourceCurrencyId = 4,
                TargetCurrencyId = 1,
                RateValue = 0.40m,
                EffectiveDate = new DateOnly(2026, 5, 31),
                IsActive = true,
                IsUsedInCalculation = true
            }
        );
    }
}
