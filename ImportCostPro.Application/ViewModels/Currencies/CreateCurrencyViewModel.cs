using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Currencies;

public class CreateCurrencyViewModel
{
    [Required(ErrorMessage = "El nombre de la moneda es requerido.")]
    [StringLength(100)]
    [Display(Name = "Nombre de Moneda")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "El código es requerido.")]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "El código debe tener exactamente 3 caracteres.")]
    [Display(Name = "Código ISO (Ej. USD)")]
    public required string IsoCode { get; set; }

    [Required(ErrorMessage = "El símbolo es requerido.")]
    [StringLength(10, ErrorMessage = "El símbolo no puede exceder los 10 caracteres.")]
    [Display(Name = "Símbolo (Ej. $)")]
    public required string Symbol { get; set; }

    [Display(Name = "Es Moneda Local")]
    public bool IsLocalCurrency { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}

