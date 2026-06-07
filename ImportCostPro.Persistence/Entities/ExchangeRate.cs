namespace ImportCostPro.Persistence.Entities;

public class ExchangeRate
{
    public int Id { get; set; }
    public int SourceCurrencyId { get; set; }
    public int TargetCurrencyId { get; set; }
    public decimal RateValue { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsUsedInCalculation { get; set; }

    public Currency? SourceCurrency { get; set; }
    public Currency? TargetCurrency { get; set; }
}
