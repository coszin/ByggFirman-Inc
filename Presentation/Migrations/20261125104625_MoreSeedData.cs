using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoreSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Mini excavator");

            migrationBuilder.InsertData(
                table: "for_Rents",
                columns: new[] { "Id", "Amount", "Description", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 3, 4, "Electric mixer, 160 liters.", 120m, "Concrete mixer" },
                    { 4, 2, "Compact loader for tight spaces.", 850m, "Skid steer loader" },
                    { 5, 1, "Telescopic handler, 9 m reach.", 950m, "Telehandler" },
                    { 6, 3, "Electric lift, 8 m working height.", 400m, "Scissor lift" },
                    { 7, 5, "Compacting gravel and sand.", 180m, "Plate compactor" },
                    { 8, 4, "Electric breaker, 20 kg.", 160m, "Jackhammer" },
                    { 9, 3, "Petrol generator for sites.", 140m, "Generator 5 kW" },
                    { 10, 3, "Portable compressor with hose.", 130m, "Air compressor" },
                    { 11, 6, "Wet tile saw.", 90m, "Tile cutter" },
                    { 12, 2, "Belt sander for wooden floors.", 110m, "Floor sander" },
                    { 13, 1, "Concrete wall saw.", 300m, "Wall saw" },
                    { 14, 3, "Tipping trailer, 2 tons.", 200m, "Dump trailer" },
                    { 15, 5, "Hot water pressure washer.", 100m, "Pressure washer" },
                    { 16, 40, "Temporary fence panel, 3.5 m.", 30m, "Site fence panels" },
                    { 17, 4, "Electric heater, 9 kW.", 120m, "Construction heater" },
                    { 18, 6, "Drying after water damage.", 80m, "Dehumidifier" },
                    { 19, 5, "Rotating laser with tripod.", 60m, "Laser level" },
                    { 20, 1, "Compaction in narrow trenches.", 350m, "Trench roller" },
                    { 21, 2, "Diamond core drill rig.", 170m, "Core drill" },
                    { 22, 1, "Truck crane, 10 tons.", 1100m, "Mobile crane" },
                    { 23, 8, "Mobile work platform.", 70m, "Work platform" },
                    { 24, 6, "Manual pallet truck, 2.5 tons.", 40m, "Pallet truck" },
                    { 25, 10, "Open container for waste.", 60m, "Dumpster 10 m³" }
                });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Description", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 4, "Cabinets, countertops and fittings.", 720m, "Kitchen renovation" },
                    { 5, "Laminate, parquet and vinyl floors.", 520m, "Flooring" },
                    { 6, "Wall and floor tiles.", 600m, "Tiling" },
                    { 7, "Pipes, taps and drainage.", 680m, "Plumbing" },
                    { 8, "Wiring, outlets and lighting.", 690m, "Electrical work" },
                    { 9, "New windows and frames.", 580m, "Window installation" },
                    { 10, "Interior and exterior doors.", 560m, "Door installation" },
                    { 11, "Plaster, paint and cladding.", 640m, "Facade renovation" },
                    { 12, "Walls, attics and floors.", 500m, "Insulation" },
                    { 13, "Plasterboard and finishing.", 480m, "Drywall" },
                    { 14, "Custom woodwork and framing.", 590m, "Carpentry" },
                    { 15, "Wooden and composite decks.", 610m, "Deck building" },
                    { 16, "Fences and gates.", 470m, "Fence installation" },
                    { 17, "Controlled demolition and removal.", 540m, "Demolition" },
                    { 18, "Foundations and drainage.", 750m, "Foundation work" },
                    { 19, "Slabs, steps and walls.", 620m, "Concrete work" },
                    { 20, "Brick and stone work.", 630m, "Masonry" },
                    { 21, "Gutters and downpipes.", 460m, "Gutter installation" },
                    { 22, "Turn an attic into living space.", 710m, "Attic conversion" },
                    { 23, "Moisture protection and finishing.", 690m, "Basement finishing" },
                    { 24, "Ventilation systems and ducts.", 570m, "Ventilation" },
                    { 25, "Cleaning and waste removal after work.", 380m, "Site cleanup" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Excavator");
        }
    }
}
