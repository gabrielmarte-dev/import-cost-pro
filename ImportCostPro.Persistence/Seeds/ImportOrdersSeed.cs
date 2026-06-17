using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class ImportOrdersSeed
{
    public static void Seed(EntityTypeBuilder<ImportOrder> builder)
    {
        builder.HasData(
    new ImportOrder
    {
        Id = 1,
        OrderNumber = "PO-2026-001",
        ImporterId = 1,
        SupplierId = 1,
        OriginCountryId = 2,
        CurrencyId = 2,
        OrderDate = new DateOnly(2026, 5, 20),
        TransportMode = TransportMode.Land,
        Status = Status.Open,
        EstimatedTotal = 25000m
    },
    new ImportOrder
    {
        Id = 2,
        OrderNumber = "PO-2026-002",
        ImporterId = 2,
        SupplierId = 2,
        OriginCountryId = 3,
        CurrencyId = 2,
        OrderDate = new DateOnly(2026, 5, 22),
        TransportMode = TransportMode.Air,
        Status = Status.Open,
        EstimatedTotal = 42000m
    },
    new ImportOrder
    {
        Id = 3,
        OrderNumber = "PO-2026-003",
        ImporterId = 4,
        SupplierId = 3,
        OriginCountryId = 4,
        CurrencyId = 4,
        OrderDate = new DateOnly(2026, 5, 25),
        TransportMode = TransportMode.Sea,
        Status = Status.Open,
        EstimatedTotal = 18000m
    }
);
    }
}