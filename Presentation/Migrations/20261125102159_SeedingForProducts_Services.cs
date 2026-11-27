using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedingForProducts_Services : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "for_Rents",
                columns: new[] { "Id", "Amount", "Description", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 1, 2, "Mini excavator, 3 tons.", 900m, "Excavator" },
                    { 2, 10, "Scaffolding set, per section.", 150m, "Scaffolding" }
                });

            migrationBuilder.InsertData(
                table: "services",
                columns: new[] { "Id", "Description", "HourlyRate", "Name" },
                values: new object[,]
                {
                    { 1, "Repair and replacement of roofs.", 650m, "Roof renovation" },
                    { 2, "Complete bathroom remodels.", 700m, "Bathroom renovation" },
                    { 3, "Interior and exterior painting.", 450m, "Painting" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
