using System.ComponentModel.DataAnnotations;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.Products;

public class ProductViewModel
{
    public int Id { get; set; }
    [Display(Name = "Producto")]
    public required string Name { get; set; }
    [Display(Name = "Código / SKU")]
    public required string ReferenceCode { get; set; }
    [Display(Name = "País de origen predeterminado")]
    public string? DefaultOriginCountryName { get; set; }
    [Display(Name = "Categoría arancelaria")]
    public string? TariffCategoryCode { get; set; }
    [Display(Name = "Peso unitario")]
    public decimal UnitWeight { get; set; }
    [Display(Name = "Largo")]
    public decimal? Length { get; set; }
    [Display(Name = "Ancho")]
    public decimal? Width { get; set; }
    [Display(Name = "Alto")]
    public decimal? Height { get; set; }
    [Display(Name = "Unidad de medida")]
    public required UnitOfMeasure UnitOfMeasure { get; set; }
    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
    
}