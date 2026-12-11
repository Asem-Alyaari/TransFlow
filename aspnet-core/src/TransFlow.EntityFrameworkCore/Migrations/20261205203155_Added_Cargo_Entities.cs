using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class Added_Cargo_Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BookedCargoWeightKg",
                table: "OpsTrips",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxCargoWeightKg",
                table: "OpsTrips",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 1500m);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxCargoWeightKg",
                table: "FleetVehicles",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 1500m);

            migrationBuilder.CreateTable(
                name: "CrgBaggagePolicies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FareClass = table.Column<int>(type: "int", nullable: false),
                    FreePiecesPerPassenger = table.Column<int>(type: "int", nullable: false),
                    FreeWeightKgPerPassenger = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    MaxWeightPerPieceKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 25m),
                    ExtraPieceFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ExtraKgFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_CrgBaggagePolicies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrgParcelShipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WaybillNumber = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    SenderName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SenderPhone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    SenderIdNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ReceiverName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ReceiverPhone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    ReceiverIdNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    OriginStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginStationNameSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DestinationStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinationStationNameSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    PieceCount = table.Column<int>(type: "int", nullable: false),
                    ActualWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    LengthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    WidthCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    HeightCm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    VolumetricWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ChargeableWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    DeclaredValue = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
                    ContentDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShippingFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    FragileFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    InsuranceFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TotalFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PaymentTerm = table.Column<int>(type: "int", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AssignedTripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedTripCodeSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    AssignedTripDateSnapshot = table.Column<DateOnly>(type: "date", nullable: true),
                    LoadedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ArrivedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveryOtp = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivedByName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ReceivedByIdNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    DeliveryNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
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
                    table.PrimaryKey("PK_CrgParcelShipments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrgParcelTariffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    BaseWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BaseFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ExtraKgFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    VolumetricDivisor = table.Column<int>(type: "int", nullable: false, defaultValue: 5000),
                    InsuranceRatePercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 1.50m),
                    MinInsuranceFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 10m),
                    FragileSurcharge = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false, defaultValue: 0m),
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
                    table.PrimaryKey("PK_CrgParcelTariffs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrgPassengerBaggages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BagTagNumber = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    BookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PnrSnapshot = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripCodeSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    RouteNameSnapshot = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PassengerNameSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FareClassSnapshot = table.Column<int>(type: "int", nullable: false),
                    TicketPassengerCount = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    PieceCount = table.Column<int>(type: "int", nullable: false),
                    TotalWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    FreePiecesAllowed = table.Column<int>(type: "int", nullable: false),
                    FreeWeightAllowedKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ExcessPiecesCount = table.Column<int>(type: "int", nullable: false),
                    ExcessWeightKg = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ExcessFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_CrgPassengerBaggages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrgParcelTrackingEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParcelShipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StationNameSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TripCodeSnapshot = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CrgParcelTrackingEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrgParcelTrackingEvents_CrgParcelShipments_ParcelShipmentId",
                        column: x => x.ParcelShipmentId,
                        principalTable: "CrgParcelShipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CrgBaggagePolicies_FareClass",
                table: "CrgBaggagePolicies",
                column: "FareClass",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_AssignedTripId",
                table: "CrgParcelShipments",
                column: "AssignedTripId");

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_ReceiverPhone",
                table: "CrgParcelShipments",
                column: "ReceiverPhone");

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_SenderPhone",
                table: "CrgParcelShipments",
                column: "SenderPhone");

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_Status_DestinationStationId",
                table: "CrgParcelShipments",
                columns: new[] { "Status", "DestinationStationId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_Status_OriginStationId",
                table: "CrgParcelShipments",
                columns: new[] { "Status", "OriginStationId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelShipments_WaybillNumber",
                table: "CrgParcelShipments",
                column: "WaybillNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelTariffs_Category",
                table: "CrgParcelTariffs",
                column: "Category",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrgParcelTrackingEvents_ParcelShipmentId_CreationTime",
                table: "CrgParcelTrackingEvents",
                columns: new[] { "ParcelShipmentId", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_CrgPassengerBaggages_BagTagNumber",
                table: "CrgPassengerBaggages",
                column: "BagTagNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrgPassengerBaggages_PnrSnapshot",
                table: "CrgPassengerBaggages",
                column: "PnrSnapshot");

            migrationBuilder.CreateIndex(
                name: "IX_CrgPassengerBaggages_TripId_Status",
                table: "CrgPassengerBaggages",
                columns: new[] { "TripId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CrgBaggagePolicies");

            migrationBuilder.DropTable(
                name: "CrgParcelTariffs");

            migrationBuilder.DropTable(
                name: "CrgParcelTrackingEvents");

            migrationBuilder.DropTable(
                name: "CrgPassengerBaggages");

            migrationBuilder.DropTable(
                name: "CrgParcelShipments");

            migrationBuilder.DropColumn(
                name: "BookedCargoWeightKg",
                table: "OpsTrips");

            migrationBuilder.DropColumn(
                name: "MaxCargoWeightKg",
                table: "OpsTrips");

            migrationBuilder.DropColumn(
                name: "MaxCargoWeightKg",
                table: "FleetVehicles");
        }
    }
}
