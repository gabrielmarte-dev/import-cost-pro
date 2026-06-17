
using ImportCostPro.Persistence.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ImportCostPro.Persistence.Seeds;

public static class OrderProductSeed
{
    public static void Seed(EntityTypeBuilder<OrderProduct> builder)
    {


        builder.HasData(
            new OrderProduct
            {
                Id = 1,
                ImportOrderId = 1,
                ProductId = 1,
                Quantity = 20,
                UnitPriceFOB = 950m,
                DesiredProfitMargin = 30m
            },
            new OrderProduct
            {
                Id = 2,
                ImportOrderId = 1,
                ProductId = 2,
                Quantity = 15,
                UnitPriceFOB = 280m,
                DesiredProfitMargin = 25m
            },
            new OrderProduct
            {
                Id = 3,
                ImportOrderId = 2,
                ProductId = 3,
                Quantity = 50,
                UnitPriceFOB = 1100m,
                DesiredProfitMargin = 40m
            },
            new OrderProduct
            {
                Id = 4,
                ImportOrderId = 2,
                ProductId = 4,
                Quantity = 5,
                UnitPriceFOB = 3500m,
                DesiredProfitMargin = 35m
            },
            new OrderProduct
            {
                Id = 5,
                ImportOrderId = 3,
                ProductId = 5,
                Quantity = 8,
                UnitPriceFOB = 4200m,
                DesiredProfitMargin = 28m
            },
            new OrderProduct
            {
                Id = 6,
                ImportOrderId = 3,
                ProductId = 6,
                Quantity = 12,
                UnitPriceFOB = 650m,
                DesiredProfitMargin = 22m
            }
        );
    }
}