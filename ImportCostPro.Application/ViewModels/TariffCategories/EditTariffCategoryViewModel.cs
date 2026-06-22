namespace ImportCostPro.Application.ViewModels.TariffCategories;
public class EditTariffCategoryViewModel : CreateTariffCategoryViewModel
{
    public int Id { get; set; }
    public bool HasDependencies { get; set; }
}