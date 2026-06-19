using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.Countries;

public class CountriesOptionViewModel : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}