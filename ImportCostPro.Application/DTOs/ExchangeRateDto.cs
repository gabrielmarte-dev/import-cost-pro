namespace ImportCostPro.Application.DTOs;

public class ExchangeRateDto
{
    public int Id { get; set; }
    public int SourceCurrencyId { get; set; }
    public string? SourceCurrencyIsoCode { get; set; }
    public int TargetCurrencyId { get; set; }
    public string? TargetCurrencyIsoCode { get; set; }
    public decimal RateValue { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public bool IsActive { get; set; }
    public bool IsUsedInCalculation { get; set; }
}

