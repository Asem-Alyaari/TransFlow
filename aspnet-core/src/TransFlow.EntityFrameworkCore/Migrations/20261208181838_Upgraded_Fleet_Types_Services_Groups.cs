using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class Upgraded_Fleet_Types_Services_Groups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminNumber",
                table: "FleetVehicles",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CostCenter",
                table: "FleetVehicles",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "FleetVehicles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ForeignDescription",
                table: "FleetVehicles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ForeignName",
                table: "FleetVehicles",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ForeignStatusDescription",
                table: "FleetVehicles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LicenseExpiry",
                table: "FleetVehicles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ManufactureYear",
                table: "FleetVehicles",
                type: "int",
                nullable: false,
                defaultValue: 2024);

            migrationBuilder.AddColumn<string>(
                name: "Model",
                table: "FleetVehicles",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "FleetVehicles",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Odometer",
                table: "FleetVehicles",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "PrimaryDefaultDriverId",
                table: "FleetVehicles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondaryDefaultDriverId",
                table: "FleetVehicles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusDescription",
                table: "FleetVehicles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VehicleGroupId",
                table: "FleetVehicles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VehicleNumber",
                table: "FleetVehicles",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "FleetVehicleServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ForeignName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ForeignDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_FleetVehicleServices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FleetVehicleTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ForeignName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ForeignDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_FleetVehicleTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FleetVehicleGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VehicleTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ForeignName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    SteeringOnLeft = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DecksCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    AutoNumberSeats = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    AlphanumericNumbering = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    TotalSeats = table.Column<int>(type: "int", nullable: false),
                    SeatLayoutJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    table.PrimaryKey("PK_FleetVehicleGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FleetVehicleGroups_FleetVehicleTypes_VehicleTypeId",
                        column: x => x.VehicleTypeId,
                        principalTable: "FleetVehicleTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FleetVehicleGroupServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmountOrPercent = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    IsPercentage = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Currency = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FleetVehicleGroupServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FleetVehicleGroupServices_FleetVehicleGroups_VehicleGroupId",
                        column: x => x.VehicleGroupId,
                        principalTable: "FleetVehicleGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FleetVehicleGroupServices_FleetVehicleServices_VehicleServiceId",
                        column: x => x.VehicleServiceId,
                        principalTable: "FleetVehicleServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql(
                """
                UPDATE FleetVehicles
                SET VehicleNumber = LEFT(COALESCE(NULLIF(LTRIM(RTRIM(PlateNumber)), N''), CAST(Id AS NVARCHAR(32))), 32),
                    Name = CASE
                        WHEN NULLIF(LTRIM(RTRIM(Name)), N'') IS NULL THEN LEFT(COALESCE(NULLIF(LTRIM(RTRIM(Type)), N''), PlateNumber), 128)
                        ELSE Name
                    END,
                    Model = CASE
                        WHEN Model IS NULL THEN LEFT(NULLIF(LTRIM(RTRIM(Type)), N''), 128)
                        ELSE Model
                    END
                WHERE VehicleNumber = N'' OR VehicleNumber IS NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicles_PrimaryDefaultDriverId",
                table: "FleetVehicles",
                column: "PrimaryDefaultDriverId");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicles_SecondaryDefaultDriverId",
                table: "FleetVehicles",
                column: "SecondaryDefaultDriverId");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicles_TenantId_VehicleNumber",
                table: "FleetVehicles",
                columns: new[] { "TenantId", "VehicleNumber" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicles_VehicleGroupId",
                table: "FleetVehicles",
                column: "VehicleGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleGroups_IsActive",
                table: "FleetVehicleGroups",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleGroups_TenantId_Name",
                table: "FleetVehicleGroups",
                columns: new[] { "TenantId", "Name" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleGroups_VehicleTypeId",
                table: "FleetVehicleGroups",
                column: "VehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleGroupServices_VehicleGroupId_VehicleServiceId",
                table: "FleetVehicleGroupServices",
                columns: new[] { "VehicleGroupId", "VehicleServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleGroupServices_VehicleServiceId",
                table: "FleetVehicleGroupServices",
                column: "VehicleServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleServices_IsActive",
                table: "FleetVehicleServices",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleServices_TenantId_Name",
                table: "FleetVehicleServices",
                columns: new[] { "TenantId", "Name" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleTypes_IsActive",
                table: "FleetVehicleTypes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FleetVehicleTypes_TenantId_Name",
                table: "FleetVehicleTypes",
                columns: new[] { "TenantId", "Name" },
                unique: true,
                filter: "IsDeleted = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_FleetVehicles_FleetDrivers_PrimaryDefaultDriverId",
                table: "FleetVehicles",
                column: "PrimaryDefaultDriverId",
                principalTable: "FleetDrivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FleetVehicles_FleetDrivers_SecondaryDefaultDriverId",
                table: "FleetVehicles",
                column: "SecondaryDefaultDriverId",
                principalTable: "FleetDrivers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FleetVehicles_FleetVehicleGroups_VehicleGroupId",
                table: "FleetVehicles",
                column: "VehicleGroupId",
                principalTable: "FleetVehicleGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FleetVehicles_FleetDrivers_PrimaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_FleetVehicles_FleetDrivers_SecondaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_FleetVehicles_FleetVehicleGroups_VehicleGroupId",
                table: "FleetVehicles");

            migrationBuilder.DropTable(
                name: "FleetVehicleGroupServices");

            migrationBuilder.DropTable(
                name: "FleetVehicleGroups");

            migrationBuilder.DropTable(
                name: "FleetVehicleServices");

            migrationBuilder.DropTable(
                name: "FleetVehicleTypes");

            migrationBuilder.DropIndex(
                name: "IX_FleetVehicles_PrimaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropIndex(
                name: "IX_FleetVehicles_SecondaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropIndex(
                name: "IX_FleetVehicles_TenantId_VehicleNumber",
                table: "FleetVehicles");

            migrationBuilder.DropIndex(
                name: "IX_FleetVehicles_VehicleGroupId",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "AdminNumber",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "CostCenter",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "ForeignDescription",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "ForeignName",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "ForeignStatusDescription",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "LicenseExpiry",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "ManufactureYear",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "Model",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "Odometer",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "PrimaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "SecondaryDefaultDriverId",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "StatusDescription",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "VehicleGroupId",
                table: "FleetVehicles");

            migrationBuilder.DropColumn(
                name: "VehicleNumber",
                table: "FleetVehicles");
        }
    }
}
