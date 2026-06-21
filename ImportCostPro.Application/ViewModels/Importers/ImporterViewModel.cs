using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Importers;

public class ImporterViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nombre de la Empresa")]
    public required string BusinessName { get; set; }

    [Display(Name = "RNC")]
    public required string TaxIdentification { get; set; }

    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

    [Display(Name = "Dirección")]
    public string? Address { get; set; }

    [Display(Name = "País")]
    public string? CountryName { get; set; }

    [Display(Name = "Estado")]
    public bool IsActive { get; set; }
}

