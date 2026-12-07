using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBC_Travel.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCarNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 2,
                column: "CarsAvailable",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 2,
                column: "CarsAvailable",
                value: 4);
        }
    }
}
