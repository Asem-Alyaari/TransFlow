using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class Added_Pricing_Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrcRefundPolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    FreeWindowMinutes = table.Column<int>(type: "int", nullable: false),
                    AllowDateChange = table.Column<bool>(type: "bit", nullable: false),
                    AllowSeatChange = table.Column<bool>(type: "bit", nullable: false),
                    ModFeeType = table.Column<int>(type: "int", nullable: false),
                    ModFeeValue = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    MaxMods = table.Column<int>(type: "int", nullable: false),
                    CutoffHours = table.Column<int>(type: "int", nullable: false),
                    NoShowPercent = table.Column<int>(type: "int", nullable: false),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrcRefundPolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrcRoutePricingConfigs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StandardRatePerKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 1.0m),
                    FirstClassRatePerKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 1.4m),
                    VipRatePerKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 1.8m),
                    EnabledClassesCsv = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ServiceFeePercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 5.0m),
                    IsActivated = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrcRoutePricingConfigs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrcSeasonalFactors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Label = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Multiplier = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 1.0m),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ExtraProperties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrcSeasonalFactors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrcRefundTiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RefundPolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HoursBeforeDeparture = table.Column<int>(type: "int", nullable: false),
                    RefundPercent = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrcRefundTiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrcRefundTiers_PrcRefundPolicies_RefundPolicyId",
                        column: x => x.RefundPolicyId,
                        principalTable: "PrcRefundPolicies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrcSegmentFares",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoutePricingConfigId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ToStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FromStopOrder = table.Column<int>(type: "int", nullable: false),
                    ToStopOrder = table.Column<int>(type: "int", nullable: false),
                    FareClass = table.Column<int>(type: "int", nullable: false),
                    DistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DeleterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrcSegmentFares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrcSegmentFares_PrcRoutePricingConfigs_RoutePricingConfigId",
                        column: x => x.RoutePricingConfigId,
                        principalTable: "PrcRoutePricingConfigs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrcRefundPolicies_IsActive",
                table: "PrcRefundPolicies",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PrcRefundTiers_RefundPolicyId_HoursBeforeDeparture",
                table: "PrcRefundTiers",
                columns: new[] { "RefundPolicyId", "HoursBeforeDeparture" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrcRoutePricingConfigs_RouteId",
                table: "PrcRoutePricingConfigs",
                column: "RouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrcSeasonalFactors_Code",
                table: "PrcSeasonalFactors",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrcSeasonalFactors_IsActive",
                table: "PrcSeasonalFactors",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_PrcSegmentFares_RouteId_FromStationId_ToStationId_FareClass",
                table: "PrcSegmentFares",
                columns: new[] { "RouteId", "FromStationId", "ToStationId", "FareClass" });

            migrationBuilder.CreateIndex(
                name: "IX_PrcSegmentFares_RoutePricingConfigId_FromStationId_ToStationId_FareClass",
                table: "PrcSegmentFares",
                columns: new[] { "RoutePricingConfigId", "FromStationId", "ToStationId", "FareClass" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrcRefundTiers");

            migrationBuilder.DropTable(
                name: "PrcSeasonalFactors");

            migrationBuilder.DropTable(
                name: "PrcSegmentFares");

            migrationBuilder.DropTable(
                name: "PrcRefundPolicies");

            migrationBuilder.DropTable(
                name: "PrcRoutePricingConfigs");
        }
    }
}
