using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.TariffCategories;

public class TariffCategoriesOptionViewModel  : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}