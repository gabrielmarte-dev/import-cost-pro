namespace ImportCostPro.Persistence.Config;

using ImportCostPro.Persistence.Interfaces;
using ImportCostPro.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

public static class PersistenceDependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IImporterRepository, ImporterRepository>();
        services.AddScoped<ISupplierRepository, SupplierRepository>();
        services.AddScoped<ITariffCategoryRepository, TariffCategoryRepository>();
        services.AddScoped<ITaxConfigurationRepository, TaxConfigurationRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IExchangeRateRepository, ExchangeRateRepository>();
        services.AddScoped<IImportOrderRepository, ImportOrderRepository>();
        services.AddScoped<ILandedCostRepository, LandedCostRepository>();
        services.AddScoped<IImportExpenseRepository, ImportExpenseRepository>();
        services.AddScoped<IOrderProductRepository, OrderProductRepository>();

        return services;
    }
}
