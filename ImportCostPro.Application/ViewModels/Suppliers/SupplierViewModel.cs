using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Application.ViewModels.Suppliers;

public class SupplierViewModel
{
    public int Id { get; set; }

    [Display(Name = "Nombre de la Empresa")]
    public required string Name { get; set; }

    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [Display(Name = "Correo Electrónico")]
    public string? Email { get; set; }

     [Display(Name = "País")]
    public string? CountryName { get; set; }

    [Display(Name = "Moneda Principal")]
    public string? MainCurrencyName { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;

    
}

