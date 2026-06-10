
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Persistence.Entities;

public class ImportOrder
{
    public int Id { get; set; }
    public required string OrderNumber { get; set; }
    public int ImporterId { get; set; }
    public int SupplierId { get; set; }
    public int OriginCountryId { get; set; }
    public int CurrencyId { get; set; }
    public DateOnly OrderDate { get; set; }
    public TransportMode TransportMode { get; set; }
    public Status Status { get; set; }
    public decimal EstimatedTotal { get; set; }

    public Importer? Importer { get; set; }
    public Supplier? Supplier { get; set; }
    public Country? OriginCountry { get; set; }
    public Currency? Currency { get; set; }

    public ICollection<OrderProduct> OrderProducts { get; set; } = [];
    public ICollection<ImportExpense> ImportExpenses { get; set; } = [];
    public CalculationResult? CalculationResult { get; set; }
}
