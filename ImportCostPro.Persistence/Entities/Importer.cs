namespace ImportCostPro.Persistence.Entities;

public class Importer
{
    public int Id { get; set; }
    public required string BusinessName { get; set; }
    public required string TaxIdentification { get; set; }
    public required int CountryId { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public required bool IsActive { get; set; }

    public Country? Country { get; set; }
    public ICollection<ImportOrder>? ImportOrders { get; set; }
}
