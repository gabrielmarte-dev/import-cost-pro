using System.Reflection;
using ImportCostPro.Persistence.Entities;
using ImportCostPro.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;

namespace ImportCostPro.Persistence.Context;

public class ImportCostDbContext : DbContext
{
    public ImportCostDbContext(DbContextOptions<ImportCostDbContext> options) : base(options) { }

    public DbSet<Country> Countries { get; set; }
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<Importer> Importers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<TariffCategory> TariffCategories { get; set; }
    public DbSet<TaxConfiguration> TaxConfigurations { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ExchangeRate> ExchangeRates { get; set; }
    public DbSet<ImportOrder> ImportOrders { get; set; }
    public DbSet<OrderProduct> OrderProducts { get; set; }
    public DbSet<ImportExpense> ImportExpenses { get; set; }
    public DbSet<CalculationResult> CalculationResults { get; set; }
    public DbSet<CalculationResultDetail> CalculationResultDetails { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Appy existing configurations from classes implementing IEntityTypeConfiguration<T>
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Apply our organized seeds
        modelBuilder.ApplySeeds();
    }
}
