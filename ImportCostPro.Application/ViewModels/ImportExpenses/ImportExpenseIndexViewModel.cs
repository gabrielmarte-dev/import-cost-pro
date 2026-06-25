using ImportCostPro.Application.DTOs;

namespace ImportCostPro.Application.ViewModels.ImportExpenses;

public class ImportExpenseIndexViewModel
{
    public int? SelectedOrderId { get; set; }
    public List<ImportOrderDto> AvailableOrders { get; set; } = [];
    public List<ImportExpenseDto> Expenses { get; set; } = [];
}
