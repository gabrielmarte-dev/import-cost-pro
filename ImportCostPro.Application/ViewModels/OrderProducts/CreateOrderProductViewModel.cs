using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Products;

namespace ImportCostPro.Application.ViewModels.OrderProducts;

public class CreateOrderProductViewModel
{

    public int OrderId { get; set; }
    [Required(ErrorMessage = "Debe seleccionar un producto.")]
    [Display(Name = "Producto a Importar")]
    public int ProductId { get; set; }
    public IEnumerable<ProductsOptionViewModel> AvailableProducts { get; set; } = [];

    [Required(ErrorMessage = "La cantidad es requerida.")]
    [Range(typeof(decimal), "0.0001", "999999999", ErrorMessage = "La cantidad debe ser mayor que 0.")]
    [Display(Name = "Cantidad")]
    public decimal Quantity { get; set; }

    [Required(ErrorMessage = "El precio unitario es requerido.")]
    [Range(typeof(decimal), "0.0001", "999999999.99", ErrorMessage = "El precio unitario FOB debe ser mayor que 0.")]
    [Display(Name = "Precio FOB Unitario")]
    public decimal UnitPriceFOB { get; set; }

    [Required(ErrorMessage = "El margen de ganancia deseado es requerido.")]
    [Range(typeof(decimal), "0", "99.9999", ErrorMessage = "El margen de ganancia debe ser mayor o igual que 0 y menor que 100.")]
    [Display(Name = "Margen de Ganancia Deseado (%)")]
    public decimal DesiredProfitMargin { get; set; }
}
