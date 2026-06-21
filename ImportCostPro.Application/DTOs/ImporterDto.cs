namespace ImportCostPro.Application.DTOs;

public class ImporterDto
{
    public int Id { get; set; }
    public required string BusinessName { get; set; }
    public string? CountryName { get; set; }
    public required int CountryId { get; set; }
    public required string TaxIdentification { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}