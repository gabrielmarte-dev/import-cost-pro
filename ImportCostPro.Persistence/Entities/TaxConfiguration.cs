namespace ImportCostPro.Persistence.Entities;

public class TaxConfiguration
{
    public int Id { get; set; }
    public decimal GeneralITBISPercentage { get; set; }
    public decimal CustomsServiceRatePercentage { get; set; }
}
