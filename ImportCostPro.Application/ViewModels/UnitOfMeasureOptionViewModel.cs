using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels;

public class UnitOfMeasureOptionViewModel : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}