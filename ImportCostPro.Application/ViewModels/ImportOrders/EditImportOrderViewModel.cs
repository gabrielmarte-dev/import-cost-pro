namespace ImportCostPro.Application.ViewModels.ImportOrders;

public class EditImportOrderViewModel : CreateImportOrderViewModel
{
    public int Id { get; set; }
    public bool HasCalculationResult { get; set; }
}
