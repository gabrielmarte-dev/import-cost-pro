namespace ImportCostPro.Persistence.Entities;

public class Supplier
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int CountryId { get; set; }
    public int CurrencyId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; }

    public Country? Country { get; set; }
    public Currency? Currency { get; set; }
    public ICollection<ImportOrder>? ImportOrders { get; set; }
}
