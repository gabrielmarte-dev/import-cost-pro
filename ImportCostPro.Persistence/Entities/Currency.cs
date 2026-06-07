namespace ImportCostPro.Persistence.Entities;

public class Currency
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string IsoCode { get; set; }
    public required string Symbol { get; set; }
    public bool IsLocalCurrency { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Supplier>? Suppliers { get; set; }
    public ICollection<ExchangeRate>? SourceExchangeRates { get; set; }
    public ICollection<ExchangeRate>? TargetExchangeRates { get; set; }
    public ICollection<ImportOrder>? ImportOrders { get; set; }
    public ICollection<ImportExpense>? ImportExpenses { get; set; }
    public ICollection<CalculationResult>? CalculationResults { get; set; }
}
