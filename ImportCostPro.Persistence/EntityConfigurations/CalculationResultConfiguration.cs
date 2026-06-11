using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class CalculationResultConfiguration : IEntityTypeConfiguration<CalculationResult>
{
    public void Configure(EntityTypeBuilder<CalculationResult> builder)
    {
        #region Basic Configuration
        builder.HasKey(c => c.Id);
        builder.ToTable("CalculationResults");
        #endregion

        #region Property Configurations
        builder.Property(c => c.TotalFOBOriginal).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalFOBLocal).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalFreight).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalInsurance).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalCIF).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalTariff).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalSelectiveTax).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalCustomsService).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalITBIS).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalLocalExpenses).HasColumnType("decimal(18,2)");
        builder.Property(c => c.TotalImportCost).HasColumnType("decimal(18,2)");
        builder.Property(c => c.ExchangeRateUsed).HasColumnType("decimal(18,6)");
        #endregion

        #region Relationships
        builder.HasMany(c => c.CalculationResultDetails)
            .WithOne(d => d.CalculationResult)
            .HasForeignKey(d => d.CalculationResultId)
            .OnDelete(DeleteBehavior.Cascade);
        #endregion
    }
}