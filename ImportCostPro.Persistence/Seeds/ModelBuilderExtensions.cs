using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Seeds;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// Extension method to apply all database seeds in an organized manner.
    /// Easy to scale: Just add new module seeds here.
    /// </summary>
    public static void ApplySeeds(this ModelBuilder modelBuilder)
    {
        CountriesSeed.Seed(modelBuilder.Entity<Country>());
        CurrenciesSeed.Seed(modelBuilder.Entity<Currency>());
        ImportersSeed.Seed(modelBuilder.Entity<Importer>());
        SuppliersSeed.Seed(modelBuilder.Entity<Supplier>());
        TariffCategoriesSeed.Seed(modelBuilder.Entity<TariffCategory>());
        TaxConfigurationsSeed.Seed(modelBuilder.Entity<TaxConfiguration>());
        ProductsSeed.Seed(modelBuilder.Entity<Product>());
        ExchangeRatesSeed.Seed(modelBuilder.Entity<ExchangeRate>());
        ImportOrdersSeed.Seed(modelBuilder.Entity<ImportOrder>());
        OrderProductSeed.Seed(modelBuilder.Entity<OrderProduct>());
        
        // Add new modules here in the future
        // Modules placeholders: 
        // ProductsSeed.Seed(modelBuilder.Entity<Product>());
        // ExchangeRatesSeed.Seed(modelBuilder.Entity<ExchangeRate>());
        // ImportOrdersSeed.Seed(modelBuilder.Entity<ImportOrder>());
        // etc.
    }
}
