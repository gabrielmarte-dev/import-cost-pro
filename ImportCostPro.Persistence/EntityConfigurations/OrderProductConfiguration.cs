using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
{
    public void Configure(EntityTypeBuilder<OrderProduct> builder)
    {
        #region Basic Configuration
        builder.HasKey(o => o.Id);
        builder.ToTable("OrderProducts");
        #endregion

        #region Property Configurations
        builder.Property(o => o.Quantity).HasColumnType("decimal(18,4)");
        builder.Property(o => o.UnitPriceFOB).HasColumnType("decimal(18,2)");
        builder.Property(o => o.DesiredProfitMargin).HasColumnType("decimal(18,4)");
        builder.HasIndex(o => new { o.ImportOrderId, o.ProductId }).IsUnique();
        #endregion

        #region Relationships
        builder.HasOne(op => op.ImportOrder)
            .WithMany(o => o.OrderProducts)
            .HasForeignKey(op => op.ImportOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(op => op.Product)
            .WithMany(p => p.OrderProducts)
            .HasForeignKey(op => op.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}
