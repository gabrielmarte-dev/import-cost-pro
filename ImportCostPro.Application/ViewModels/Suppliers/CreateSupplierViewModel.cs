using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.Currencies;

namespace ImportCostPro.Application.ViewModels.Suppliers;

public class CreateSupplierViewModel
{
    [Display(Name = "Nombre del Proveedor")]
    [Required(ErrorMessage = "El Nombre del Proveedor es obligatorio.")]
    [MaxLength(150, ErrorMessage = "El Nombre del Proveedor no puede superar los 150 caracteres.")]
    public required string Name { get; set; }

    [Display(Name = "País")]
    [Required(ErrorMessage = "El País es obligatorio.")]
    public int? CountryId { get; set; }
    public IEnumerable<CountriesOptionViewModel> AvailableCountries { get; set; } = [];

    [Display(Name = "Correo Electrónico")]
    [EmailAddress(ErrorMessage = "El Correo Electrónico no tiene un formato válido.")]
    [MaxLength(100, ErrorMessage = "El Correo Electrónico no puede superar los 100 caracteres.")]
    public string? Email { get; set; }

    [Display(Name = "Teléfono")]
    [StringLength(20, ErrorMessage = "El Teléfono no puede superar los 20 caracteres.")]
    public string? Phone { get; set; }

    [Display(Name = "Moneda Principal")]
    [Required(ErrorMessage = "La Moneda Principal es obligatoria.")]
    public int? MainCurrencyId { get; set; }
    public IEnumerable<CurrenciesOptionViewModel> AvailableCurrencies { get; set; } = [];

    [Display(Name = "Estado")]
    public bool IsActive { get; set; } = true;
}

