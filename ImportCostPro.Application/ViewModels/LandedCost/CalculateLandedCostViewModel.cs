using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.LandedCost;

public class CalculateLandedCostViewModel
{
    public int ImportOrderId { get; set; }
    [Display(Name = "Orden de importación")]
    public string? OrderNumber { get; set; }
    public string? Status { get; set; }
    [Display(Name = "FOB total")]
    public decimal TotalFOB { get; set; }
}

