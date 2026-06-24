using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Application.ViewModels.Importers;
using ImportCostPro.Application.ViewModels.Suppliers;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.ImportOrders;

public class CreateImportOrderViewModel
{
    [Required(ErrorMessage = "El número de orden es requerido.")]
    [StringLength(30, ErrorMessage = "El número de orden no puede exceder los 30 caracteres.")]
    [Display(Name = "Número de Orden")]
    public required string OrderNumber { get; set; }

    [Required(ErrorMessage = "Debe seleccionar un importador.")]
    [Display(Name = "Importador")]
    public int ImporterId { get; set; }
    public IEnumerable<ImporterOptionViewModel> AvailableImporters { get; set; } = [];
    [Required(ErrorMessage = "Debe seleccionar un proveedor.")]
    [Display(Name = "Proveedor")]
    public int SupplierId { get; set; }
    public IEnumerable<SuppliersOptionViewModel> AvailableSuppliers { get; set; } = [];

    [Required(ErrorMessage = "Debe seleccionar un país de origen.")]
    [Display(Name = "País de Origen")]
    public int OriginCountryId { get; set; }
    public IEnumerable<CountriesOptionViewModel> AvailableCountries { get; set; } = [];

    [Required(ErrorMessage = "Debe seleccionar una moneda.")]
    [Display(Name = "Moneda")]
    public int CurrencyId { get; set; }
    public IEnumerable<CurrenciesOptionViewModel> AvailableCurrencies { get; set; } = [];

    [Required(ErrorMessage = "La fecha de la orden es requerida.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de la Orden")]
    public DateOnly OrderDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "El modo de transporte es requerido.")]
    [Display(Name = "Modo de Transporte")]
    public TransportMode? TransportMode { get; set; }
    public IEnumerable<TransportMode> AvailableTransportModes { get; set; } = [];
}
