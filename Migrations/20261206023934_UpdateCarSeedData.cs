using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBC_Travel.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCarSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 6, "Fuel-efficient and a great pick for city driving.", 45m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CarsAvailable", "Description", "PickupLocation", "PricePerDay" },
                values: new object[] { 4, "Plenty of space for luggage and enjoy the whole family.", "Toronto Downtown", 80m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 9, "Affordable midsize sedan heated seats.", 55m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 6, "Drop the top and enjoy the ocean smell.", 145m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 7, "Seven seats and sliding doors. Ideal for family trips.", 95m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 2, "Discover road to Banff and the Rocky Mountains.", 115m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 15, "The most comfortable way to explore Montreal.", 60m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 8, "Fuel-efficient and easy to park. A great pick for city driving.", 59m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CarsAvailable", "Description", "PickupLocation", "PricePerDay" },
                values: new object[] { 5, "Roomy SUV with all-wheel drive, plenty of space for luggage and the whole family.", "Toronto Pearson Airport (YYZ)", 89m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 6, "Comfortable midsize sedan with Apple CarPlay and Android Auto.", 64m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 2, "Drop the top and drive the Sea-to-Sky Highway in style.", 129m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 4, "Seven seats and sliding doors. Ideal for group trips.", 99m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 3, "Ready for the road to Banff and the Rocky Mountains.", 105m });

            migrationBuilder.UpdateData(
                table: "CarRentals",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CarsAvailable", "Description", "PricePerDay" },
                values: new object[] { 10, "The most affordable way to explore Old Montreal.", 49m });
        }
    }
}
