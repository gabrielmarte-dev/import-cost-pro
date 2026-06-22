using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.TariffCategories;
public class TariffCategoryViewModel
{
    public int Id { get; set; }
    [Display(Name = "Código Arancelario")]
    public required string TariffCode { get; set; }

    [Display(Name = "Descripción")]
    public required string Description { get; set; }

    [Display(Name = "Porcentaje de Arancel")]
    public decimal TariffPercentage { get; set; }

    [Display(Name = "Aplica ITBIS")]
    public bool AppliesITBIS { get; set; }

    [Display(Name = "Aplica Impuesto Selectivo")]
    public bool AppliesSelectiveTax { get; set; }

    [Display(Name = "Porcentaje de Impuesto Selectivo")]
    public decimal? SelectiveTaxPercentage { get; set; }

    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
}
