using ImportCostPro.Application.ViewModels.OrderProducts;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.ImportOrders;

public class ImportOrderDetailViewModel
{
    public int Id { get; set; }
    public string? OrderNumber { get; set; }
    public string? ImporterName { get; set; }
    public string? SupplierName { get; set; }
    public string? OriginCountryName { get; set; }
    public string? CurrencyCode { get; set; }
    public DateOnly OrderDate { get; set; }
    public TransportMode TransportMode { get; set; }
    public Status Status { get; set; }
    public decimal TotalFOB { get; set; }
    public decimal TotalWeight { get; set; }
    public decimal TotalQuantity { get; set; }
    public decimal TotalVolume { get; set; }
    public decimal EstimatedTotal { get; set; }

    public List<OrderProductViewModel> OrderProducts { get; set; } = new();
    public List<ImportExpenseDto> ImportExpenses { get; set; } = new();
    public CalculationResultDto? CalculationResult { get; set; }
}

