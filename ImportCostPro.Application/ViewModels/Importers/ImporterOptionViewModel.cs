using ImportCostPro.Application.Interfaces.Generic;

namespace ImportCostPro.Application.ViewModels.Importers;

public class ImporterOptionViewModel  : ISelectOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}