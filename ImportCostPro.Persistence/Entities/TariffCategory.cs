namespace ImportCostPro.Persistence.Entities;

public class TariffCategory
{
    public int Id { get; set; }
    public required string TariffCode { get; set; }
    public required string Description { get; set; }
    public decimal TariffPercentage { get; set; }
    public bool AppliesITBIS { get; set; }
    public bool AppliesSelectiveTax { get; set; }
    public decimal? SelectiveTaxPercentage { get; set; }
    public bool IsActive { get; set; }

    public ICollection<Product>? Products { get; set; }
}
