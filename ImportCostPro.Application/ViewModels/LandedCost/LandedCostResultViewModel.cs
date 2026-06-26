namespace ImportCostPro.Application.ViewModels.LandedCost;

public class LandedCostResultViewModel
{
    public int ImportOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public decimal TotalImportCost { get; set; }
    public string? LocalCurrencyCode { get; set; }
}

