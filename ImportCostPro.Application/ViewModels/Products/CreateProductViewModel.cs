using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.TariffCategories;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.Products;

public class CreateProductViewModel : IValidatableObject
{
    [Required(ErrorMessage = "El nombre del producto es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre no puede superar los 150 caracteres.")]
    [Display(Name = "Nombre del Producto")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "El código o SKU del producto es requerido.")]
    [StringLength(50, ErrorMessage = "El código no puede superar los 50 caracteres.")]
    [Display(Name = "Código / SKU")]
    public required string ReferenceCode { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un país de origen predeterminado.")]
    [Display(Name = "País de Origen Predeterminado")]
    public int? DefaultOriginCountryId { get; set; }
    public IEnumerable<CountriesOptionViewModel> AvailableOriginCountries { get; set; } = [];

    [Required(ErrorMessage = "Debe seleccionar una categoría arancelaria.")]
    [Display(Name = "Categoría Arancelaria")]
    public int? TariffCategoryId { get; set; }
    public IEnumerable<TariffCategoriesOptionViewModel> AvailableTariffCategories { get; set; } = [];

    [Required(ErrorMessage = "El peso unitario es requerido.")]
    [Range(0.01, 999999.99, ErrorMessage = "El peso unitario debe ser un valor mayor a cero.")]
    [Display(Name = "Peso Unitario")]
    public decimal UnitWeight { get; set; }

    [Display(Name = "Largo (Opcional)")]
    [Range(0.01, 999999.99, ErrorMessage = "El largo debe ser un valor mayor a cero.")]
    public decimal? Length { get; set; }

    [Display(Name = "Ancho (Opcional)")]
    [Range(0.01, 999999.99, ErrorMessage = "El ancho debe ser un valor mayor a cero.")]
    public decimal? Width { get; set; }

    [Display(Name = "Alto (Opcional)")]
    [Range(0.01, 999999.99, ErrorMessage = "El alto debe ser un valor mayor a cero.")]
    public decimal? Height { get; set; }

    [Required(ErrorMessage = "La unidad de medida es requerida.")]
    [Display(Name = "Unidad de Medida")]
    public UnitOfMeasure UnitOfMeasure { get; set; }
    public IEnumerable<UnitOfMeasure> AvailableUnitsOfMeasure { get; set; } = [];

    [Display(Name = "Descripción (Opcional)")]
    [StringLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres.")]
    public string? Description { get; set; }

    [Display(Name = "Estado Activo")]
    public required bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if ((Length.HasValue || Width.HasValue || Height.HasValue) &&
            !(Length.HasValue && Width.HasValue && Height.HasValue))
        {
            yield return new ValidationResult(
                "Si se proporciona una dimensión, se deben proporcionar todas las dimensiones (largo, ancho y alto).",
                new[] { nameof(Length), nameof(Width), nameof(Height) }
            );
        }
    }
}
