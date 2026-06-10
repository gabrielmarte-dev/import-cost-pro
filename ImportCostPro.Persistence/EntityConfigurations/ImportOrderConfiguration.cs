using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class ImportOrderConfiguration : IEntityTypeConfiguration<ImportOrder>
{
    public void Configure(EntityTypeBuilder<ImportOrder> builder)
    {
        #region Basic Configuration
        builder.HasKey(o => o.Id);
        builder.ToTable("ImportOrders");
        #endregion

        #region Property Configurations
        builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(30);
        builder.Property(o => o.EstimatedTotal).HasColumnType("decimal(18,2)");
        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.Property(o => o.OrderDate).IsRequired();
        #endregion

        #region Relationships
        builder.HasOne(o => o.Importer)
            .WithMany(i => i.ImportOrders)
            .HasForeignKey(o => o.ImporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Supplier)
            .WithMany(s => s.ImportOrders)
            .HasForeignKey(o => o.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.OriginCountry)
            .WithMany(c => c.ImportOrders)
            .HasForeignKey(o => o.OriginCountryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.Currency)
            .WithMany(cur => cur.ImportOrders)
            .HasForeignKey(o => o.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.OrderProducts)
            .WithOne(op => op.ImportOrder)
            .HasForeignKey(op => op.ImportOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(o => o.ImportExpenses)
            .WithOne(oe => oe.ImportOrder)
            .HasForeignKey(oe => oe.ImportOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.CalculationResult)
            .WithOne(cr => cr.ImportOrder)
            .HasForeignKey<CalculationResult>(cr => cr.ImportOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
    }
}