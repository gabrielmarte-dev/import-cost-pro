
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Persistence.Entities;

public class ImportExpense
{
    public int Id { get; set; }
    public int ImportOrderId { get; set; }
    public ExpenseType ExpenseType { get; set; }
    public decimal Amount { get; set; }
    public int CurrencyId { get; set; }
    public DistributionMethod DistributionMethod { get; set; }
    public DateOnly ExpenseDate { get; set; }

    public ImportOrder? ImportOrder { get; set; }
    public Currency? Currency { get; set; }
}
