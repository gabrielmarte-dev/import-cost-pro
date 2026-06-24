using System.ComponentModel.DataAnnotations;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.ImportOrders;

public class ImportOrderViewModel
{
    public int Id { get; set; }
    [Display(Name = "No. Orden")]
    public required string OrderNumber { get; set; }
    [Display(Name = "Importador")]
    public string? ImporterName { get; set; }
    [Display(Name = "Proveedor")]
    public string? SupplierName { get; set; }
    [Display(Name = "País origen")]
    public string? OriginCountryName { get; set; }
    [Display(Name = "Moneda")]
    public string? CurrencyCode { get; set; }
    [Display(Name = "Fecha")]
    public DateOnly OrderDate { get; set; }
    [Display(Name = "Modalidad transp.")]
    public TransportMode TransportMode { get; set; }
    [Display(Name = "Estado")]
    public Status Status { get; set; }
    [Display(Name = "Fob Total")]
    public decimal TotalFOB { get; set; }
    [Display(Name = "Total est. importación")]
    public decimal EstimatedTotal { get; set; }
    public string? EstimatedTotalCurrencyCode { get; set; }
    public bool HasCalculationResult { get; set; }
}
