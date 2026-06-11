using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class CalculationResultDetailConfiguration : IEntityTypeConfiguration<CalculationResultDetail>
{
    public void Configure(EntityTypeBuilder<CalculationResultDetail> builder)
    {
        #region Basic Configuration
        builder.HasKey(c => c.Id);
        builder.ToTable("CalculationResultDetails");
        #endregion

        #region Property Configurations
        builder.Property(c => c.Quantity).HasColumnType("decimal(18,2)");
        builder.Property(c => c.FOBLocal).HasColumnType("decimal(18,2)");
        builder.Property(c => c.AssignedFreight).HasColumnType("decimal(18,2)");
        builder.Property(c => c.AssignedInsurance).HasColumnType("decimal(18,2)");
        builder.Property(c => c.CIF).HasColumnType("decimal(18,2)");
        builder.Property(c => c.Tariff).HasColumnType("decimal(18,2)");
        builder.Property(c => c.SelectiveTax).HasColumnType("decimal(18,2)");
        builder.Property(c => c.CustomsService).HasColumnType("decimal(18,2)");
        builder.Property(c => c.ITBIS).HasColumnType("decimal(18,2)");
        builder.Property(c => c.AssignedLocalExpenses).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalImportCost).HasColumnType("decimal(18,2)");
        builder.Property(c => c.UnitImportCost).HasColumnType("decimal(18,2)");
        builder.Property(c => c.SuggestedSalePrice).HasColumnType("decimal(18,2)");
        #endregion
    }
}