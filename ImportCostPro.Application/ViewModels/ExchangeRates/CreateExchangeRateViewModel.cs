using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Currencies;

namespace ImportCostPro.Application.ViewModels.ExchangeRates;

public class CreateExchangeRateViewModel
{
    [Display(Name = "Moneda de Origen")]
    [Required(ErrorMessage = "Debe seleccionar una moneda de origen.")]
    public int SourceCurrencyId { get; set; }
    public IEnumerable<CurrenciesOptionViewModel> AvailableSourceCurrencies { get; set; } = [];
    [Display(Name = "Moneda de Destino")]
    [Required(ErrorMessage = "Debe seleccionar una moneda de destino.")]
    public int TargetCurrencyId { get; set; }
    public IEnumerable<CurrenciesOptionViewModel> AvailableTargetCurrencies { get; set; } = [];

    [Display(Name = "Valor de tasa")]
    [Required(ErrorMessage = "Debe ingresar un valor para la tasa de cambio.")]
    [Range(0.0001, double.MaxValue, ErrorMessage = "El valor de la tasa debe ser mayor a cero.")]
    public decimal RateValue { get; set; }

    [Required(ErrorMessage = "La fecha es requerida.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de la Tasa")]
    public DateOnly EffectiveDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Estado Activo")]
    public required bool IsActive { get; set; } = true;
}