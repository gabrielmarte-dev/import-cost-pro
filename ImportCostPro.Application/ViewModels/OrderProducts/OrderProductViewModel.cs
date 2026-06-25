using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.OrderProducts;

public class OrderProductViewModel
{
    public int Id { get; set; }
    [Display(Name = "Producto")]
    public string? ProductName { get; set; }
    [Display(Name = "Cantidad")]
    public decimal Quantity { get; set; }
    [Display(Name = "Precio FOB Unitario")]
    public decimal UnitPriceFOB { get; set; }
    [Display(Name = "Total FOB")]
    public decimal TotalFob { get; set; }
    [Display(Name = "Peso Total (kg)")]
    public decimal TotalWeight { get; set; }
    [Display(Name = "Volumen Total (m³)")]
    public decimal? TotalVolume { get; set; }
    [Display(Name = "Margen de Ganancia Deseado (%)")]
    public decimal DesiredProfitMargin { get; set; }

}
