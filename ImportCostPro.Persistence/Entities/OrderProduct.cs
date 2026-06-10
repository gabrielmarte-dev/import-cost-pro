namespace ImportCostPro.Persistence.Entities;

public class OrderProduct
{
    public int Id { get; set; }
    public int ImportOrderId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPriceFOB { get; set; }
    public decimal DesiredProfitMargin { get; set; }

    public ImportOrder? ImportOrder { get; set; }
    public Product? Product { get; set; }
}