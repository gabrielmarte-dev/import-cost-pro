using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Countries;

namespace ImportCostPro.Application.ViewModels.Importers;

public class CreateImporterViewModel
{
    [Display(Name = "Nombre de la Empresa")]
    [Required(ErrorMessage = "El Nombre de la Empresa es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El Nombre de la Empresa no puede superar los 150 caracteres.")]
    public required string BusinessName { get; set; }

    [Display(Name = "Número de Identificación Fiscal (RNC)")]
    [Required(ErrorMessage = "El Número de Identificación Fiscal es obligatorio.")]
    [StringLength(20, ErrorMessage = "El Número de Identificación Fiscal no puede superar los 20 caracteres.")]
    public required string TaxIdentification { get; set; }

    [Display(Name = "Teléfono")]
    [StringLength(20, ErrorMessage = "El Teléfono no puede superar los 20 caracteres.")]
    public string? Phone { get; set; }

    [Display(Name = "Correo Electrónico")]
    [EmailAddress(ErrorMessage = "El Correo Electrónico no tiene un formato válido.")]
    [MaxLength(100, ErrorMessage = "El Correo Electrónico no puede superar los 100 caracteres.")]
    public string? Email { get; set; }

    [Display(Name = "Dirección")]
    [MaxLength(250, ErrorMessage = "La Dirección no puede superar los 250 caracteres.")]
    public string? Address { get; set; }

    [Display(Name = "País")]
    [Required(ErrorMessage = "El País es obligatorio.")]
    public int? CountryId { get; set; }
    public IEnumerable<CountriesOptionViewModel> AvailableCountries { get; set; } = [];

    [Display(Name = "Estado")]
    public bool IsActive { get; set; } = true;
}

