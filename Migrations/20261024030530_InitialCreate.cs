using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GBC_Travel.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Airline = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    FlightNumber = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Origin = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Destination = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Stops = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    SeatsAvailable = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Address = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    StarRating = table.Column<int>(type: "integer", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    RoomsAvailable = table.Column<int>(type: "integer", nullable: false),
                    Amenities = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    GalleryUrls = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "Airline", "ArrivalTime", "DepartureTime", "Description", "Destination", "FlightNumber", "ImageUrl", "Origin", "Price", "SeatsAvailable", "Stops" },
                values: new object[,]
                {
                    { 1, "Air Canada", new DateTime(2026, 11, 2, 10, 40, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 8, 15, 0, 0, DateTimeKind.Unspecified), "A nonstop with complimentary snacks and seatback entertainment.", "Vancouver (YVR)", "AC123", null, "Toronto (YYZ)", 349m, 40, 0 },
                    { 2, "WestJet", new DateTime(2026, 11, 2, 15, 52, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 11, 30, 0, 0, DateTimeKind.Unspecified), "A free streaming entertainment on your own seat.", "Vancouver (YVR)", "WS705", null, "Toronto (YYZ)", 372m, 16, 0 },
                    { 3, "Porter", new DateTime(2026, 11, 2, 19, 20, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 14, 5, 0, 0, DateTimeKind.Unspecified), "Enjoy your complimentary beer and wine.", "Vancouver (YVR)", "PD511", null, "Toronto (YYZ)", 398m, 5, 1 },
                    { 4, "Air Canada", new DateTime(2026, 11, 2, 23, 10, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 2, 19, 45, 0, 0, DateTimeKind.Unspecified), "On time for a late dinner in Vancouver.", "Vancouver (YVR)", "AC131", null, "Toronto (YYZ)", 415m, 16, 0 },
                    { 5, "Porter", new DateTime(2026, 11, 5, 10, 20, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), "Quick hop to Montreal with wide legroom and complimentary snacks.", "Montreal (YUL)", "PD210", null, "Toronto (YYZ)", 189m, 55, 0 },
                    { 6, "WestJet", new DateTime(2026, 11, 12, 16, 35, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 12, 13, 10, 0, 0, DateTimeKind.Unspecified), "Fast gateway to the Rockies.", "Calgary (YYC)", "WS624", null, "Toronto (YYZ)", 329m, 33, 0 },
                    { 7, "Air Canada", new DateTime(2026, 11, 9, 15, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 9, 7, 0, 0, 0, DateTimeKind.Unspecified), "Back to Toronto by mid-afternoon enjoy your day.", "Toronto (YYZ)", "AC611", null, "Vancouver (YVR)", 361m, 70, 0 },
                    { 8, "Air Canada", new DateTime(2026, 11, 21, 8, 20, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 20, 21, 30, 0, 0, DateTimeKind.Unspecified), "Overnight transatlantic flight. Meals and two checked bags included.", "London (LHR)", "AC856", null, "Toronto (YYZ)", 889m, 34, 0 }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "Amenities", "Description", "GalleryUrls", "ImageUrl", "Location", "Name", "PricePerNight", "RoomsAvailable", "StarRating" },
                values: new object[,]
                {
                    { 1, "249 Queen's Quay West", "Free Wi-Fi, Pool, Parking, Breakfast, Pet Friendly", "Steps from the downtown Toronto, restaurants and bars are a step away. Enjoy the room with your pet .", "/images/radisson-2.jpg;/images/radisson-3.jpg;/images/radisson-4.jpg", "/images/radisson.jpg", "Toronto, ON", "Radisson Blu Toronto Downtown", 331m, 12, 4 },
                    { 2, "438 rue Saint Francois Xavier", "Free Wi-Fi, Laundry, Air conditioning", "A short walk from Notre Dame Basilica, provides a coffee shop/cafe, dry cleaning/laundry services, and a restaurant.", "/images/EmbassySuites-2.jpg;/images/EmbassySuites-3.jpg;/images/EmbassySuites-4.jpg", "/images/EmbassySuites.jpg", "Montreal, QC", "Embassy Suites Montreal", 207m, 20, 3 },
                    { 3, "1253 Johnston St", "Free Wi-Fi, Spa, Pool, Room service, Restaurant, Hot tub ", "Enjoy your stay easy to get around and close to bars and cafes.", "/images/grandville-2.jpg;/images/grandville-3.jpg;/images/grandville-4.jpg", "/images/grandville.jpg", "Vancouver, BC", "Granville Island Hotel", 225m, 6, 5 },
                    { 4, "1029 Banff Avenue", "Free Wi-Fi, Hot Tub, Breakfast, Ski Storage, Parking", "Only moments from the Banff Rocky Mountain Resort are top-rated ski trails, scenic hiking paths and much more.", "/images/rocky-2.jpg;/images/rocky-3.jpg;/images/rocky-4.jpg", "/images/rocky.jpg", "Banff, AB", "Banff Rocky Mountain Resort", 149m, 9, 4 },
                    { 5, "30 Widmer St", "Free Wi-Fi, Parking, Elevator, Family rooms", "Located in Toronto city center, guests can enjoy a fitness center, bar, and 24-hour front desk", "/images/riu-2.jpg;/images/riu-3.jpg;/images/riu-4.jpg", "/images/riu.jpg", "Toronto, ON", "Riu Plaza Toronto", 591m, 30, 3 },
                    { 6, "51 Camden St", "Free Wi-Fi, Spa, Pool, Gym, Restaurant, Concierge", "High-floor rooms in the financial district with a rooftop lounge.", "/images/acehotel-2.jpg;/images/acehotel-3.jpg;/images/acehotel-4.jpg", "/images/acehotel.jpg", "Toronto, ON", "Ace Hotel Toronto", 441m, 4, 4 },
                    { 7, "180 West Georgia St", "24-hour front desk, Bar, Facilities for disabled guests", "Featuring an indoor pool and hot tub, this central Vancouver hotel provides guestrooms with free WiFi.", "/images/sandman-2.jpg;/images/sandman-3.jpg;/images/sandman-4.jpg", "/images/sandman.jpg", "Vancouver, BC", "Sandman Signature Vancouver", 200m, 11, 4 },
                    { 8, "6361 Fallsview Boulevard", "Free Wi-Fi, Non-smoking rooms, Breakfast, Wellness, Private Parking", "Wake up to a view of the Falls. Many area attractions can be found within 15 minutes’ walk.", "/images/hilton-2.jpg;/images/hilton-3.jpg;/images/hilton-4.jpg", "/images/hilton.jpg", "Niagara Falls, ON", "Hilton Niagara Falls", 161m, 15, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "Hotels");
        }
    }
}
