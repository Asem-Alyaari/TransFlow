using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class Added_Bookings_Entities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BkgBookings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Pnr = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    TripType = table.Column<int>(type: "int", nullable: false),
                    BookerPhone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PrimaryPassengerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    OutboundTripId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundTripCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OutboundRouteName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    OutboundTripDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OutboundDepartureTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    OutboundArrivalTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    OutboundFromStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundFromStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    OutboundToStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OutboundToStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    OutboundFromStopOrder = table.Column<int>(type: "int", nullable: false),
                    OutboundToStopOrder = table.Column<int>(type: "int", nullable: false),
                    OutboundPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ReturnTripId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnTripCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    ReturnRouteName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ReturnTripDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ReturnDepartureTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    ReturnArrivalTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    ReturnFromStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnFromStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ReturnToStationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReturnToStationName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    ReturnFromStopOrder = table.Column<int>(type: "int", nullable: true),
                    ReturnToStopOrder = table.Column<int>(type: "int", nullable: true),
                    ReturnPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    BaseAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    ServiceFeePercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 5.0m),
                    ServiceFeeAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    CardLast4 = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ModificationCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                    RefundAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    CancellationFee = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_BkgBookings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BkgRentalRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestCode = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    BusType = table.Column<int>(type: "int", nullable: false),
                    PassengerCount = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DurationDays = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    BudgetMin = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    BudgetMax = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    StartPointName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EndPointName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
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
                    table.PrimaryKey("PK_BkgRentalRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BkgBookingPassengers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LegType = table.Column<int>(type: "int", nullable: false),
                    PassengerName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IdNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    SeatNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    SeatPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BkgBookingPassengers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BkgBookingPassengers_BkgBookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "BkgBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BkgRentalQuotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RentalRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VehicleModelSnapshot = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    VehiclePlateSnapshot = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IncludedServicesCsv = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ValidUntil = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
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
                    table.PrimaryKey("PK_BkgRentalQuotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BkgRentalQuotes_BkgRentalRequests_RentalRequestId",
                        column: x => x.RentalRequestId,
                        principalTable: "BkgRentalRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BkgRentalRequestStops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RentalRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StopOrder = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BkgRentalRequestStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BkgRentalRequestStops_BkgRentalRequests_RentalRequestId",
                        column: x => x.RentalRequestId,
                        principalTable: "BkgRentalRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookingPassengers_BookingId_LegType",
                table: "BkgBookingPassengers",
                columns: new[] { "BookingId", "LegType" });

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookings_BookerPhone",
                table: "BkgBookings",
                column: "BookerPhone");

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookings_OutboundTripId",
                table: "BkgBookings",
                column: "OutboundTripId");

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookings_Pnr",
                table: "BkgBookings",
                column: "Pnr",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookings_ReturnTripId",
                table: "BkgBookings",
                column: "ReturnTripId");

            migrationBuilder.CreateIndex(
                name: "IX_BkgBookings_Status_CreationTime",
                table: "BkgBookings",
                columns: new[] { "Status", "CreationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_BkgRentalQuotes_RentalRequestId_Status",
                table: "BkgRentalQuotes",
                columns: new[] { "RentalRequestId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_BkgRentalRequests_RequestCode",
                table: "BkgRentalRequests",
                column: "RequestCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BkgRentalRequests_Status_StartDate",
                table: "BkgRentalRequests",
                columns: new[] { "Status", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_BkgRentalRequestStops_RentalRequestId_StopOrder",
                table: "BkgRentalRequestStops",
                columns: new[] { "RentalRequestId", "StopOrder" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BkgBookingPassengers");

            migrationBuilder.DropTable(
                name: "BkgRentalQuotes");

            migrationBuilder.DropTable(
                name: "BkgRentalRequestStops");

            migrationBuilder.DropTable(
                name: "BkgBookings");

            migrationBuilder.DropTable(
                name: "BkgRentalRequests");
        }
    }
}
