using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Countries;

public class CountryViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nombre del País")]
    public required string Name { get; set; }

    [Display(Name = "Código ISO")]
    public required string IsoCode { get; set; }

    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
}