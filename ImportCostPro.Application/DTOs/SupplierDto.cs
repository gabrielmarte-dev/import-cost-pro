namespace ImportCostPro.Application.DTOs;

public class SupplierDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public int CountryId { get; set; }
    public string? CountryName { get; set; }
    public int CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
}