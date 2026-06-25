using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.DTOs;

public class ImportExpenseDto
{
    public int Id { get; set; }
    public int ImportOrderId { get; set; }
    public string? OrderNumber { get; set; }
    public Status OrderStatus { get; set; }
    public ExpenseType ExpenseType { get; set; }
    public decimal Amount { get; set; }
    public int CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public DistributionMethod DistributionMethod { get; set; }
    public DateOnly ExpenseDate { get; set; }
}

