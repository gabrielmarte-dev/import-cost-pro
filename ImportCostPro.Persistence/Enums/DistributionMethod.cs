using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Persistence.Enums;

public enum DistributionMethod
{
    [Display(Name = "Por Peso")]
    ByWeight,
    [Display(Name = "Por Volumen")]
    ByVolume,
    [Display(Name = "Por Valor FOB")]
    ByValue,
    [Display(Name = "Por Cantidad")]
    ByQuantity
}
