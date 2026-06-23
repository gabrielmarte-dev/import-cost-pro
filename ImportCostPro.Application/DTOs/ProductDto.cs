using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string ReferenceCode { get; set; }
    public int DefaultOriginCountryId { get; set; }
    public string? DefaultOriginCountryName { get; set; }
    public int TariffCategoryId { get; set; }
    public string? TariffCategoryCode { get; set; }
    public decimal UnitWeight { get; set; }
    public decimal? Length { get; set; }
    public decimal? Width { get; set; }
    public decimal? Height { get; set; }
    public UnitOfMeasure UnitOfMeasure { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}