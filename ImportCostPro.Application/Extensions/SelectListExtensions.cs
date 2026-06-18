using ImportCostPro.Application.Common;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.Interfaces.Generic;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Application.ViewModels.Importers;
using ImportCostPro.Application.ViewModels.Products;
using ImportCostPro.Application.ViewModels.Suppliers;
using ImportCostPro.Application.ViewModels.TariffCategories;

namespace ImportCostPro.Application.Extensions;

public static class SelectListExtensions
{
    public static async Task<IEnumerable<CountriesOptionViewModel>> ToSelectListAsync(
        this ICountryService service, int? selectedId = null)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            c => c.Id,
            c => c.Name,
            (id, name) => new CountriesOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    public static async Task<IEnumerable<CurrenciesOptionViewModel>> ToSelectListAsync(
        this ICurrencyService service, int? selectedId = null, bool useDetailedFormat = false)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            c => c.Id,
            c => useDetailedFormat ? $"{c.IsoCode} - {c.Name}" : c.Name,
            (id, name) => new CurrenciesOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    public static async Task<IEnumerable<ImporterOptionViewModel>> ToSelectListAsync(
        this IImporterService service, int? selectedId = null)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            i => i.Id,
            i => i.BusinessName,
            (id, name) => new ImporterOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    public static async Task<IEnumerable<SuppliersOptionViewModel>> ToSelectListAsync(
        this ISupplierService service, int? selectedId = null)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            s => s.Id,
            s => s.Name,
            (id, name) => new SuppliersOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    public static async Task<IEnumerable<ProductsOptionViewModel>> ToSelectListAsync(
        this IProductService service, int? selectedId = null)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            p => p.Id,
            p => p.Name,
            (id, name) => new ProductsOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    public static async Task<IEnumerable<TariffCategoriesOptionViewModel>> ToSelectListAsync(
        this ITariffCategoryService service, int? selectedId = null)
    {
        return await GetActiveSelectListAsync(
            service.GetAllActiveAsync,
            service.GetByIdAsync,
            t => t.Id,
            t => t.Description,
            (id, name) => new TariffCategoriesOptionViewModel { Id = id, Name = name },
            "(Inactiva)",
            selectedId
        );
    }

    private static async Task<IEnumerable<TOption>> GetActiveSelectListAsync<TEntity, TOption>(
        Func<Task<GenericResult<IEnumerable<TEntity>>>> getAllActive,
        Func<int, Task<GenericResult<TEntity>>> getById,
        Func<TEntity, int> getEntityId,
        Func<TEntity, string> getEntityName,
        Func<int, string, TOption> createOption,
        string inactiveText,
        int? currentId = null)
        where TOption : ISelectOption
    {
        var result = await getAllActive();
        var list = new List<TOption>();

        if (result.IsSuccess && result.Value != null)
        {
            list.AddRange(
                result.Value.Select(x =>
                    createOption(
                        getEntityId(x),
                        getEntityName(x)
                    )
                )
            );
        }

        if (currentId.HasValue &&
            !list.Any(x => x.Id == currentId.Value))
        {
            var entityResult = await getById(currentId.Value);

            if (entityResult.IsSuccess && entityResult.Value != null)
            {
                list.Add(
                    createOption(
                        getEntityId(entityResult.Value),
                        $"{getEntityName(entityResult.Value)} {inactiveText}"
                    )
                );
            }
        }

        return list;
    }
}
