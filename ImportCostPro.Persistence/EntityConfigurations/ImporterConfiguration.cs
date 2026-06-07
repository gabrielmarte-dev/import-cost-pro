using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class ImporterConfiguration : IEntityTypeConfiguration<Importer>
{
    public void Configure(EntityTypeBuilder<Importer> builder)
    {
        #region Basic Configuration
        builder.HasKey(i => i.Id);
        builder.ToTable("Importers");
        #endregion

        #region Property Configurations
        builder.Property(i => i.BusinessName).IsRequired().HasMaxLength(150);
        builder.Property(i => i.TaxIdentification).IsRequired().HasMaxLength(20);
        builder.Property(i => i.Phone).HasMaxLength(20);
        builder.Property(i => i.Email).HasMaxLength(100);
        builder.Property(i => i.Address).HasMaxLength(250);
        builder.HasIndex(i => i.TaxIdentification).IsUnique();
        #endregion

        #region Relationships
        builder.HasMany(i => i.ImportOrders)
            .WithOne(o => o.Importer)
            .HasForeignKey(o => o.ImporterId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}