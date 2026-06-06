using System.ComponentModel.DataAnnotations;

namespace ImportCostPro.Persistence.Enums;

public enum ExpenseType
{
    [Display(Name = "Flete internacional")]
    Freight,
    [Display(Name = "Seguro internacional")]
    Insurance,
    [Display(Name = "Gastos portuarios")]
    PortCharges,
    [Display(Name = "Transporte local")]
    LocalTransport,
    [Display(Name = "Honorarios aduanales")]
    CustomsFees,
    [Display(Name = "Almacenaje")]
    Warehousing,
    [Display(Name = "Manejo de carga")]
    CargoHandling,
    [Display(Name = "Otros gastos")]
    Others
}
