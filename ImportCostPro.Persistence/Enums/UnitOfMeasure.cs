using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Persistence.Enums;

public enum UnitOfMeasure
{
    [Display(Name = "Unidad")]
    Unit,
    [Display(Name = "Caja")]
    Box,
    [Display(Name = "Paquete")]
    Package,
    [Display(Name = "Docena")]
    Dozen,
    [Display(Name = "Galón")]
    Gallon,
    [Display(Name = "Kilogramo")]
    Kilogram,
    [Display(Name = "Metro")]
    Meter,
    [Display(Name = "Litro")]
    Liter
}