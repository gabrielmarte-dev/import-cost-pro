using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Persistence.Enums;

public enum Status
{
    [Display(Name = "Abierta")]
    Open,
    [Display(Name = "Calculada")]
    Calculated,
    [Display(Name = "Cerrada")]
    Closed,
    [Display(Name = "Cancelada")]
    Cancelled
}
