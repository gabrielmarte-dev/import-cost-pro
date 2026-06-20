using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Currencies;

public class CurrencyViewModel
{
    public int Id { get; set; }
    
    [Display(Name = "Nombre")]
    public required string Name { get; set; }

    [Display(Name = "Código ISO")]
    public required string IsoCode { get; set; }

    [Display(Name = "Símbolo")]
    public required string Symbol { get; set; }

    [Display(Name = "Moneda Local")]
    public bool IsLocalCurrency { get; set; }

    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
}

