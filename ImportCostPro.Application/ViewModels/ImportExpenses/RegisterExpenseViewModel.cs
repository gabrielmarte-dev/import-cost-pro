using System.ComponentModel.DataAnnotations;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.ViewModels.ImportExpenses;

public class RegisterExpenseViewModel
{
    [Required]
    public int ImportOrderId { get; set; }
    public string? OrderNumber { get; set; }

    [Required(ErrorMessage = "El tipo de gasto es requerido.")]
    [Display(Name = "Tipo de gasto")]
    public ExpenseType? ExpenseType { get; set; }

    [Required(ErrorMessage = "El monto es requerido.")]
    [Range(typeof(decimal), "0.0001", "999999999.99", ErrorMessage = "El monto del gasto debe ser mayor que 0.")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "La moneda es requerida.")]
    [Display(Name = "Moneda")]
    public int CurrencyId { get; set; }
    public IEnumerable<CurrenciesOptionViewModel> AvailableCurrencies { get; set; } = [];

    [Required(ErrorMessage = "El método de distribución es requerido.")]
    [Display(Name = "Método de distribución")]
    public DistributionMethod? DistributionMethod { get; set; }

    [Required(ErrorMessage = "La fecha del gasto es requerida.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateOnly ExpenseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}

