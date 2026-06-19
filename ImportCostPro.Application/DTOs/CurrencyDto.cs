namespace ImportCostPro.Application.DTOs;

public class CurrencyDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string IsoCode { get; set; }
    public required string Symbol { get; set; }
    public bool IsLocalCurrency { get; set; }
    public bool IsActive { get; set; }
}

