using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        #region Basic Configuration
        builder.HasKey(p => p.Id);
        builder.ToTable("Products");
        #endregion

        #region Property Configurations
        builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
        builder.Property(p => p.ReferenceCode).IsRequired().HasMaxLength(50);
        builder.Property(p => p.UnitWeight).HasColumnType("decimal(18,4)");
        builder.Property(p => p.Length).HasColumnType("decimal(18,4)");
        builder.Property(p => p.Width).HasColumnType("decimal(18,4)");
        builder.Property(p => p.Height).HasColumnType("decimal(18,4)");
        builder.Property(p => p.Description).HasMaxLength(250);
        builder.HasIndex(p => p.ReferenceCode).IsUnique();
        #endregion

        #region Relationships
        builder.HasMany(p => p.OrderProducts)
            .WithOne(op => op.Product)
            .HasForeignKey(op => op.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.CalculationResultDetails)
            .WithOne(crd => crd.Product)
            .HasForeignKey(crd => crd.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}