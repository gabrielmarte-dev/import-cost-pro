namespace ImportCostPro.Application.Config;

using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ICurrencyService, CurrencyService>();
        services.AddScoped<IImporterService, ImporterService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<ITariffCategoryService, TariffCategoryService>();
        services.AddScoped<ITaxConfigurationService, TaxConfigurationService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IExchangeRateService, ExchangeRateService>();
        services.AddScoped<IImportOrderService, ImportOrderService>();
        services.AddScoped<ILandedCostService, LandedCostService>();
        services.AddScoped<IImportExpenseService, ImportExpenseService>();
        services.AddScoped<IOrderProductService, OrderProductService>();

        return services;
    }
}
