using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransFlow.Migrations
{
    /// <inheritdoc />
    public partial class AddStationGeoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CityId",
                table: "OpsStations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CountryId",
                table: "OpsStations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ForeignName",
                table: "OpsStations",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpsStations_CityId",
                table: "OpsStations",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_OpsStations_CountryId",
                table: "OpsStations",
                column: "CountryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OpsStations_CityId",
                table: "OpsStations");

            migrationBuilder.DropIndex(
                name: "IX_OpsStations_CountryId",
                table: "OpsStations");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "OpsStations");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "OpsStations");

            migrationBuilder.DropColumn(
                name: "ForeignName",
                table: "OpsStations");
        }
    }
}
