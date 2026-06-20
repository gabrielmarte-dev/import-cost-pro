using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.Currencies;

public class CurrenciesOptionViewModel  : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}