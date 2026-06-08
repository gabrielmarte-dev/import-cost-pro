using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        #region Basic Configuration
        builder.HasKey(s => s.Id);
        builder.ToTable("Suppliers");
        #endregion

        #region Property Configurations
        builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
        builder.Property(s => s.Email).HasMaxLength(100);
        builder.Property(s => s.Phone).HasMaxLength(20);
        #endregion

        #region Relationships
        builder.HasMany(s => s.ImportOrders)
            .WithOne(o => o.Supplier)
            .HasForeignKey(o => o.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}