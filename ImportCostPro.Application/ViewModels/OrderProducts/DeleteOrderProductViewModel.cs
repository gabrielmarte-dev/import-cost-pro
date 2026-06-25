using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.OrderProducts;

public class DeleteProductViewModel
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    [Display(Name = "Producto")]
    public string? ProductName { get; set; }
    [Display(Name = "Cantidad")]
    public decimal Quantity { get; set; }
    [Display(Name = "Total FOB")]
    public decimal TotalFob { get; set; }
}