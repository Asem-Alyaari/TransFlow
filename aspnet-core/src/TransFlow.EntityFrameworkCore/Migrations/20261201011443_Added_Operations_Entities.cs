using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class Added_Operations_Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OpsRoutes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShortName = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TotalDistanceKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    EstimatedDurationMinutes = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_OpsRoutes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpsStations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    City = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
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
                    table.PrimaryKey("PK_OpsStations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpsTripManifestPassengers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Pnr = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PassengerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IdNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SeatNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    PickupStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickupStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    DropoffStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DropoffStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsCheckedIn = table.Column<bool>(type: "bit", nullable: false),
                    CheckedInAt = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_OpsTripManifestPassengers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpsTripSeatReservations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SeatNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    FromStopOrder = table.Column<int>(type: "int", nullable: false),
                    ToStopOrder = table.Column<int>(type: "int", nullable: false),
                    BookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpsTripSeatReservations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpsTrips",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DepartureTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    FareClass = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VehicleModelSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    VehiclePlateSnapshot = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    DriverId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DriverNameSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TotalSeats = table.Column<int>(type: "int", nullable: false),
                    BookedSeats = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ActualDepartureTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_OpsTrips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpsTrips_OpsRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "OpsRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OpsRouteStops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StopOrder = table.Column<int>(type: "int", nullable: false),
                    AllowPickup = table.Column<bool>(type: "bit", nullable: false),
                    AllowDropoff = table.Column<bool>(type: "bit", nullable: false),
                    DistanceFromOriginKm = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ArrivalOffsetMinutes = table.Column<int>(type: "int", nullable: false),
                    DepartureOffsetMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpsRouteStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpsRouteStops_OpsRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "OpsRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OpsRouteStops_OpsStations_StationId",
                        column: x => x.StationId,
                        principalTable: "OpsStations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OpsTripIssues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsResolved = table.Column<bool>(type: "bit", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpsTripIssues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpsTripIssues_OpsTrips_TripId",
                        column: x => x.TripId,
                        principalTable: "OpsTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OpsTripStopTimes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteStopId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StopOrder = table.Column<int>(type: "int", nullable: false),
                    ScheduledArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ScheduledDepartureTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActualArrivalTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualDepartureTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpsTripStopTimes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpsTripStopTimes_OpsStations_StationId",
                        column: x => x.StationId,
                        principalTable: "OpsStations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OpsTripStopTimes_OpsTrips_TripId",
                        column: x => x.TripId,
                        principalTable: "OpsTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OpsRoutes_IsActive",
                table: "OpsRoutes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OpsRoutes_ShortName",
                table: "OpsRoutes",
                column: "ShortName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpsRouteStops_RouteId_StopOrder",
                table: "OpsRouteStops",
                columns: new[] { "RouteId", "StopOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpsRouteStops_StationId",
                table: "OpsRouteStops",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_OpsStations_City",
                table: "OpsStations",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_OpsStations_Code",
                table: "OpsStations",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpsStations_IsActive",
                table: "OpsStations",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripIssues_TripId_IsResolved",
                table: "OpsTripIssues",
                columns: new[] { "TripId", "IsResolved" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripManifestPassengers_BookingId",
                table: "OpsTripManifestPassengers",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripManifestPassengers_Pnr",
                table: "OpsTripManifestPassengers",
                column: "Pnr");

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripManifestPassengers_TripId_IsCheckedIn",
                table: "OpsTripManifestPassengers",
                columns: new[] { "TripId", "IsCheckedIn" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTrips_DriverId_TripDate",
                table: "OpsTrips",
                columns: new[] { "DriverId", "TripDate" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTrips_RouteId_TripDate_FareClass",
                table: "OpsTrips",
                columns: new[] { "RouteId", "TripDate", "FareClass" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTrips_TripCode",
                table: "OpsTrips",
                column: "TripCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpsTrips_TripDate_Status",
                table: "OpsTrips",
                columns: new[] { "TripDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTrips_VehicleId_TripDate",
                table: "OpsTrips",
                columns: new[] { "VehicleId", "TripDate" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripSeatReservations_BookingId",
                table: "OpsTripSeatReservations",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripSeatReservations_TripId_SeatNumber_Status",
                table: "OpsTripSeatReservations",
                columns: new[] { "TripId", "SeatNumber", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripStopTimes_StationId",
                table: "OpsTripStopTimes",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_OpsTripStopTimes_TripId_StopOrder",
                table: "OpsTripStopTimes",
                columns: new[] { "TripId", "StopOrder" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OpsRouteStops");

            migrationBuilder.DropTable(
                name: "OpsTripIssues");

            migrationBuilder.DropTable(
                name: "OpsTripManifestPassengers");

            migrationBuilder.DropTable(
                name: "OpsTripSeatReservations");

            migrationBuilder.DropTable(
                name: "OpsTripStopTimes");

            migrationBuilder.DropTable(
                name: "OpsStations");

            migrationBuilder.DropTable(
                name: "OpsTrips");

            migrationBuilder.DropTable(
                name: "OpsRoutes");
        }
    }
}
