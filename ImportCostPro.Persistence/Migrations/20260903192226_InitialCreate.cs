using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ImportCostPro.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsoCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsoCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsLocalCurrency = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TariffCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TariffCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TariffPercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AppliesITBIS = table.Column<bool>(type: "bit", nullable: false),
                    AppliesSelectiveTax = table.Column<bool>(type: "bit", nullable: false),
                    SelectiveTaxPercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TariffCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TaxConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GeneralITBISPercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CustomsServiceRatePercentage = table.Column<decimal>(type: "decimal(18,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaxConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Importers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TaxIdentification = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Importers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Importers_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExchangeRates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SourceCurrencyId = table.Column<int>(type: "int", nullable: false),
                    TargetCurrencyId = table.Column<int>(type: "int", nullable: false),
                    RateValue = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    EffectiveDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsUsedInCalculation = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExchangeRates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExchangeRates_Currencies_SourceCurrencyId",
                        column: x => x.SourceCurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExchangeRates_Currencies_TargetCurrencyId",
                        column: x => x.TargetCurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Suppliers_Countries_CountryId",
                        column: x => x.CountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Suppliers_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ReferenceCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DefaultOriginCountryId = table.Column<int>(type: "int", nullable: false),
                    TariffCategoryId = table.Column<int>(type: "int", nullable: false),
                    UnitWeight = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Width = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    Height = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    UnitOfMeasure = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Countries_DefaultOriginCountryId",
                        column: x => x.DefaultOriginCountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_TariffCategories_TariffCategoryId",
                        column: x => x.TariffCategoryId,
                        principalTable: "TariffCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ImportOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ImporterId = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    OriginCountryId = table.Column<int>(type: "int", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TransportMode = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    EstimatedTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportOrders_Countries_OriginCountryId",
                        column: x => x.OriginCountryId,
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImportOrders_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImportOrders_Importers_ImporterId",
                        column: x => x.ImporterId,
                        principalTable: "Importers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImportOrders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CalculationResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImportOrderId = table.Column<int>(type: "int", nullable: false),
                    TotalFOBOriginal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalFOBLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalFreight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalInsurance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCIF = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalTariff = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalSelectiveTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCustomsService = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalITBIS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalLocalExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalImportCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LocalCurrencyId = table.Column<int>(type: "int", nullable: false),
                    ExchangeRateUsed = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CalculationDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculationResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalculationResults_Currencies_LocalCurrencyId",
                        column: x => x.LocalCurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CalculationResults_ImportOrders_ImportOrderId",
                        column: x => x.ImportOrderId,
                        principalTable: "ImportOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ImportExpenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImportOrderId = table.Column<int>(type: "int", nullable: false),
                    ExpenseType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CurrencyId = table.Column<int>(type: "int", nullable: false),
                    DistributionMethod = table.Column<int>(type: "int", nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportExpenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ImportExpenses_Currencies_CurrencyId",
                        column: x => x.CurrencyId,
                        principalTable: "Currencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ImportExpenses_ImportOrders_ImportOrderId",
                        column: x => x.ImportOrderId,
                        principalTable: "ImportOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImportOrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UnitPriceFOB = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DesiredProfitMargin = table.Column<decimal>(type: "decimal(18,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderProducts_ImportOrders_ImportOrderId",
                        column: x => x.ImportOrderId,
                        principalTable: "ImportOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CalculationResultDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CalculationResultId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FOBLocal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AssignedFreight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AssignedInsurance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CIF = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tariff = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SelectiveTax = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomsService = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ITBIS = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AssignedLocalExpenses = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalImportCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UnitImportCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SuggestedSalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalculationResultDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CalculationResultDetails_CalculationResults_CalculationResultId",
                        column: x => x.CalculationResultId,
                        principalTable: "CalculationResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CalculationResultDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "Id", "IsActive", "IsoCode", "Name" },
                values: new object[,]
                {
                    { 1, true, "DO", "República Dominicana" },
                    { 2, true, "US", "Estados Unidos" },
                    { 3, true, "CN", "China" },
                    { 4, true, "JP", "Japón" },
                    { 5, true, "DE", "Alemania" }
                });

            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "IsActive", "IsLocalCurrency", "IsoCode", "Name", "Symbol" },
                values: new object[,]
                {
                    { 1, true, true, "DOP", "Peso Dominicano", "RD$" },
                    { 2, true, false, "USD", "Dólar Estadounidense", "$" },
                    { 3, true, false, "EUR", "Euro", "€" },
                    { 4, true, false, "JPY", "Yen Japonés", "¥" }
                });

            migrationBuilder.InsertData(
                table: "TariffCategories",
                columns: new[] { "Id", "AppliesITBIS", "AppliesSelectiveTax", "Description", "IsActive", "SelectiveTaxPercentage", "TariffCode", "TariffPercentage" },
                values: new object[,]
                {
                    { 1, true, false, "Laptops y equipos informáticos", true, 0m, "8471.30.00", 10m },
                    { 2, true, false, "Monitores y pantallas LED", true, 0m, "8528.52.00", 12m },
                    { 3, true, false, "Smartphones y teléfonos móviles", true, 0m, "8517.13.00", 15m },
                    { 4, true, false, "Servidores empresariales", true, 0m, "8471.50.00", 8m },
                    { 5, true, true, "Motores eléctricos industriales", true, 5m, "8501.52.00", 20m },
                    { 6, true, false, "Muebles de oficina", true, 0m, "9403.30.00", 18m }
                });

            migrationBuilder.InsertData(
                table: "TaxConfigurations",
                columns: new[] { "Id", "CustomsServiceRatePercentage", "GeneralITBISPercentage" },
                values: new object[] { 1, 2m, 18m });

            migrationBuilder.InsertData(
                table: "ExchangeRates",
                columns: new[] { "Id", "EffectiveDate", "IsActive", "IsUsedInCalculation", "RateValue", "SourceCurrencyId", "TargetCurrencyId" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 5, 31), true, true, 58.50m, 2, 1 },
                    { 2, new DateOnly(2026, 5, 31), true, true, 65.75m, 3, 1 },
                    { 3, new DateOnly(2026, 5, 31), true, true, 0.40m, 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "Importers",
                columns: new[] { "Id", "Address", "BusinessName", "CountryId", "Email", "IsActive", "Phone", "TaxIdentification" },
                values: new object[,]
                {
                    { 1, "Av. Winston Churchill, Santo Domingo", "Importaciones Globales SRL", 1, "contacto@importglobales.do", true, "809-555-0100", "101-1234567-8" },
                    { 2, "Miami, Florida", "Atlantic Trade Corporation", 2, "info@atlantictrade.us", true, "+1-305-555-1101", "US-458721369" },
                    { 3, "Shenzhen, China", "Shenzhen Mega Imports", 3, "contact@megaimports.cn", true, "+86-755-99887766", "CN-22334455" },
                    { 4, "Osaka, Japón", "Tokyo Industrial Trading", 4, "ventas@tokyotrading.jp", true, "+81-6-22334455", "JP-66778899" },
                    { 5, "Berlin, Alemania", "Berlin Auto Parts GmbH", 5, "info@berlinauto.de", true, "+49-30-99887766", "DE-88776655" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "DefaultOriginCountryId", "Description", "Height", "IsActive", "Length", "Name", "ReferenceCode", "TariffCategoryId", "UnitOfMeasure", "UnitWeight", "Width" },
                values: new object[,]
                {
                    { 1, 3, "Laptop empresarial Dell Core i7", 2m, true, 32m, "Laptop Dell Latitude 7440", "LAP-7440", 1, 0, 1.8m, 22m },
                    { 2, 3, "Monitor LED Samsung Full HD", 45m, true, 61m, "Monitor Samsung 27", "MON-27-SAM", 2, 0, 4.5m, 18m },
                    { 3, 3, "Smartphone Apple iPhone", 1m, true, 15m, "iPhone 15 Pro", "IPH15PRO", 3, 0, 0.2m, 7m },
                    { 4, 2, "Servidor empresarial HP", 9m, true, 70m, "Servidor HP ProLiant", "HPSRV01", 4, 0, 18m, 48m },
                    { 5, 5, "Motor industrial alemán", 35m, true, 65m, "Motor Industrial Bosch", "BOSCH-MTR", 5, 0, 40m, 40m },
                    { 6, 5, "Escritorio de oficina premium", 75m, true, 140m, "Escritorio Ejecutivo", "DESK-EXEC", 6, 0, 28m, 70m }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "CountryId", "CurrencyId", "Email", "IsActive", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, 2, 2, "sales@techsolutions.us", true, "Tech Solutions Inc.", "+1-800-555-0199" },
                    { 2, 3, 2, "export@sz-electronics.cn", true, "Shenzhen Electronics", "+86-755-12345678" },
                    { 3, 4, 4, "sales@tokyocomponents.jp", true, "Tokyo Components Ltd.", "+81-3-99887766" },
                    { 4, 5, 3, "industrial@bosch.de", true, "Bosch Industrial GmbH", "+49-89-44556677" }
                });

            migrationBuilder.InsertData(
                table: "ImportOrders",
                columns: new[] { "Id", "CurrencyId", "EstimatedTotal", "ImporterId", "OrderDate", "OrderNumber", "OriginCountryId", "Status", "SupplierId", "TransportMode" },
                values: new object[,]
                {
                    { 1, 2, 25000m, 1, new DateOnly(2026, 5, 20), "PO-2026-001", 2, 0, 1, 2 },
                    { 2, 2, 42000m, 2, new DateOnly(2026, 5, 22), "PO-2026-002", 3, 0, 2, 1 },
                    { 3, 4, 18000m, 4, new DateOnly(2026, 5, 25), "PO-2026-003", 4, 0, 3, 0 }
                });

            migrationBuilder.InsertData(
                table: "OrderProducts",
                columns: new[] { "Id", "DesiredProfitMargin", "ImportOrderId", "ProductId", "Quantity", "UnitPriceFOB" },
                values: new object[,]
                {
                    { 1, 30m, 1, 1, 20m, 950m },
                    { 2, 25m, 1, 2, 15m, 280m },
                    { 3, 40m, 2, 3, 50m, 1100m },
                    { 4, 35m, 2, 4, 5m, 3500m },
                    { 5, 28m, 3, 5, 8m, 4200m },
                    { 6, 22m, 3, 6, 12m, 650m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalculationResultDetails_CalculationResultId",
                table: "CalculationResultDetails",
                column: "CalculationResultId");

            migrationBuilder.CreateIndex(
                name: "IX_CalculationResultDetails_ProductId",
                table: "CalculationResultDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_CalculationResults_ImportOrderId",
                table: "CalculationResults",
                column: "ImportOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CalculationResults_LocalCurrencyId",
                table: "CalculationResults",
                column: "LocalCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_IsoCode",
                table: "Countries",
                column: "IsoCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Currencies_IsoCode",
                table: "Currencies",
                column: "IsoCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_SourceCurrencyId",
                table: "ExchangeRates",
                column: "SourceCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_TargetCurrencyId",
                table: "ExchangeRates",
                column: "TargetCurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Importers_CountryId",
                table: "Importers",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Importers_TaxIdentification",
                table: "Importers",
                column: "TaxIdentification",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImportExpenses_CurrencyId",
                table: "ImportExpenses",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportExpenses_ImportOrderId",
                table: "ImportExpenses",
                column: "ImportOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_CurrencyId",
                table: "ImportOrders",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_ImporterId",
                table: "ImportOrders",
                column: "ImporterId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_OrderNumber",
                table: "ImportOrders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_OriginCountryId",
                table: "ImportOrders",
                column: "OriginCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ImportOrders_SupplierId",
                table: "ImportOrders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ImportOrderId_ProductId",
                table: "OrderProducts",
                columns: new[] { "ImportOrderId", "ProductId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ProductId",
                table: "OrderProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_DefaultOriginCountryId",
                table: "Products",
                column: "DefaultOriginCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ReferenceCode",
                table: "Products",
                column: "ReferenceCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_TariffCategoryId",
                table: "Products",
                column: "TariffCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CountryId",
                table: "Suppliers",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CurrencyId",
                table: "Suppliers",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_TariffCategories_TariffCode",
                table: "TariffCategories",
                column: "TariffCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalculationResultDetails");

            migrationBuilder.DropTable(
                name: "ExchangeRates");

            migrationBuilder.DropTable(
                name: "ImportExpenses");

            migrationBuilder.DropTable(
                name: "OrderProducts");

            migrationBuilder.DropTable(
                name: "TaxConfigurations");

            migrationBuilder.DropTable(
                name: "CalculationResults");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ImportOrders");

            migrationBuilder.DropTable(
                name: "TariffCategories");

            migrationBuilder.DropTable(
                name: "Importers");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "Currencies");
        }
    }
}
