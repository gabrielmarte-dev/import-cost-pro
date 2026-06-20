using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.ExchangeRates;

public class ExchangeRateViewModel
{
    public int Id { get; set; }

    [Display(Name = "Moneda de Origen")]
    public string? SourceCurrencyIsoCode { get; set; }
    [Display(Name = "Moneda de Destino")]
    public string? TargetCurrencyIsoCode { get; set; }
    [Display(Name = "Valor de tasa")]
    public decimal RateValue { get; set; }
    [Display(Name = "Fecha de vigencia")]
    public DateOnly EffectiveDate { get; set; }
    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
    public bool IsUsedInCalculation { get; set; }
}

