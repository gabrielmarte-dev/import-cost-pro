namespace ImportCostPro.Application.DTOs;

public class TariffCategoryDto
{
    public int Id { get; set; }
    public string TariffCode { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal TariffPercentage { get; set; }
    public bool AppliesITBIS { get; set; }
    public bool AppliesSelectiveTax { get; set; }
    public decimal? SelectiveTaxPercentage { get; set; }
    public bool IsActive { get; set; }
}