
using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.TariffCategories;

public class CreateTariffCategoryViewModel : IValidatableObject
{
    [Required(ErrorMessage = "El código arancelario es requerido.")]
    [StringLength(20, ErrorMessage = "El código no puede superar los 20 caracteres.")]
    [Display(Name = "Código Arancelario")]
    public required string TariffCode { get; set; }

    [Required(ErrorMessage = "La descripción o nombre de la categoría es requerido.")]
    [StringLength(150, ErrorMessage = "La descripción no puede superar los 150 caracteres.")]
    [Display(Name = "Descripción de la Categoría")]
    public required string Description { get; set; }

    [Required(ErrorMessage = "El porcentaje de arancel es requerido.")]
    [Range(0.00, 100.00, ErrorMessage = "El porcentaje de arancel debe estar entre 0.00% y 100.00%.")]
    [Display(Name = "Porcentaje de Arancel (%)")]
    public decimal TariffPercentage { get; set; }

    [Required(ErrorMessage = "Debe indicar si la categoría aplica ITBIS.")]
    [Display(Name = "Aplica ITBIS")]
    public bool AppliesITBIS { get; set; } = false;

    [Required(ErrorMessage = "Debe indicar si la categoría aplica impuesto selectivo.")]
    [Display(Name = "Aplica Impuesto Selectivo")]
    public bool AppliesSelectiveTax { get; set; } = false;

    [Range(0.00, 100.00, ErrorMessage = "El porcentaje de impuesto selectivo no puede exceder el 100.00%.")]
    [Display(Name = "Porcentaje de Impuesto Selectivo (%)")]
    public decimal? SelectiveTaxPercentage { get; set; } = 0.00m;

    [Display(Name = "Estado Activo")]
    public bool IsActive { get; set; } = true;
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AppliesSelectiveTax && (!SelectiveTaxPercentage.HasValue || SelectiveTaxPercentage <= 0))
        {
            yield return new ValidationResult(
                "El porcentaje de impuesto selectivo debe ser mayor que 0 cuando se indica que aplica impuesto selectivo.",
                new[] { nameof(SelectiveTaxPercentage) });
        }
    }
}
