using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.Suppliers;

public class SuppliersOptionViewModel  : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}