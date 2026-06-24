using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.DTOs;

public class ImportOrderDto
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public int ImporterId { get; set; }
    public string? ImporterName { get; set; }
    public int SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public int OriginCountryId { get; set; }
    public string? OriginCountryName { get; set; }
    public int CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public DateOnly OrderDate { get; set; }
    public TransportMode TransportMode { get; set; }
    public Status Status { get; set; }
    public decimal TotalFOB { get; set; }
    public decimal EstimatedTotal { get; set; }
    public bool HasCalculationResult { get; set; }
    public IEnumerable<OrderProductDto> OrderProducts { get; set; } = [];
    public IEnumerable<ImportExpenseDto> ImportExpenses { get; set; } = [];
    public CalculationResultDto? CalculationResult { get; set; }
}
