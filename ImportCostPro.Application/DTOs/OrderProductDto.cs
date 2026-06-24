using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.DTOs;

public class OrderProductDto
{
    public int Id { get; set; }
    public int ImportOrderId { get; set; }
    public int ProductId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string? CurrencyCode { get; set; }
    public Status OrderStatus { get; set; }
    public string? ProductName { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPriceFOB { get; set; }
    public decimal TotalFob { get; set; }
    public decimal TotalWeight { get; set; }
    public decimal? TotalVolume { get; set; }
    public decimal DesiredProfitMargin { get; set; }
}

