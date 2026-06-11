namespace ImportCostPro.Persistence.Entities;

public class CalculationResultDetail
{
    public int Id { get; set; }
    public int CalculationResultId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal FOBLocal { get; set; }
    public decimal AssignedFreight { get; set; }
    public decimal AssignedInsurance { get; set; }
    public decimal CIF { get; set; }
    public decimal Tariff { get; set; }
    public decimal SelectiveTax { get; set; }
    public decimal CustomsService { get; set; }
    public decimal ITBIS { get; set; }
    public decimal AssignedLocalExpenses { get; set; }
    public decimal TotalImportCost { get; set; }
    public decimal UnitImportCost { get; set; }
    public decimal SuggestedSalePrice { get; set; }

    public CalculationResult? CalculationResult { get; set; }
    public Product? Product { get; set; }
}
