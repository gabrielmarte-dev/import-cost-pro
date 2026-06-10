using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ImportCostPro.Persistence.Entities;

namespace ImportCostPro.Persistence.EntityConfigurations;

public class ImportExpenseConfiguration : IEntityTypeConfiguration<ImportExpense>
{
    public void Configure(EntityTypeBuilder<ImportExpense> builder)
    {
        #region Basic Configuration
        builder.HasKey(o => o.Id);
        builder.ToTable("ImportExpenses");
        #endregion

        #region Property Configurations
        builder.Property(o => o.Amount).HasColumnType("decimal(18,2)");
        builder.Property(o => o.ExpenseDate).IsRequired();
        builder.HasIndex(o => o.ImportOrderId);
        #endregion

        #region Relationships
        builder.HasOne(e => e.ImportOrder)
            .WithMany(o => o.ImportExpenses)
            .HasForeignKey(e => e.ImportOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Currency)
            .WithMany(c => c.ImportExpenses)
            .HasForeignKey(e => e.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
        #endregion
    }
}
