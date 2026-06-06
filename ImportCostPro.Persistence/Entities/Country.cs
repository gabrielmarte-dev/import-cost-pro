namespace ImportCostPro.Persistence.Entities;

public class Country
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string IsoCode { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Importer>? Importers { get; set; }
    public ICollection<Supplier>? Suppliers { get; set; }
    public ICollection<Product>? Products { get; set; }
    public ICollection<ImportOrder>? ImportOrders { get; set; }
}
