using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.Products;

public class ProductsOptionViewModel : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}