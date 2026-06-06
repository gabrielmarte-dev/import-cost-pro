using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Persistence.Enums;

public enum TransportMode
{
    [Display(Name = "Marítimo")]
    Sea,
    [Display(Name = "Aéreo")]
    Air,
    [Display(Name = "Terrestre")]
    Land
}
