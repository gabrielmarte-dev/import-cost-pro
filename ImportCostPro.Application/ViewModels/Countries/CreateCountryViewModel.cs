using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Countries;

public class CreateCountryViewModel
{
    [Required(ErrorMessage = "El nombre del país es requerido.")]
    [StringLength(150, ErrorMessage = "El nombre del país no puede exceder los 150 caracteres.")]
    [Display(Name = "Nombre del País")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "El código ISO es requerido.")]
    [StringLength(3, MinimumLength = 2, ErrorMessage = "El código ISO debe tener entre 2 y 3 caracteres.")]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "El código ISO solo debe contener letras.")]
    [Display(Name = "Código ISO")]
    public required string IsoCode { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}