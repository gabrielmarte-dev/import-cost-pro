namespace ImportCostPro.Application.DTOs;

public class CalculationResultDto
{
    public int Id { get; set; }
    public int ImportOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public decimal TotalFOBOriginal { get; set; }
    public decimal TotalFOBLocal { get; set; }
    public decimal TotalFreight { get; set; }
    public decimal TotalInsurance { get; set; }
    public decimal TotalCIF { get; set; }
    public decimal TotalTariff { get; set; }
    public decimal TotalSelectiveTax { get; set; }
    public decimal TotalCustomsService { get; set; }
    public decimal TotalITBIS { get; set; }
    public decimal TotalLocalExpenses { get; set; }
    public decimal TotalImportCost { get; set; }
    public int LocalCurrencyId { get; set; }
    public string? LocalCurrencyCode { get; set; }
    public decimal ExchangeRateUsed { get; set; }
    public DateOnly CalculationDate { get; set; }
    public IEnumerable<CalculationResultDetailDto> Details { get; set; } = [];
}

