using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedDetailedDesc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DetailedDescription",
                table: "services",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DetailedDescription",
                table: "for_Rents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 1,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 2,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 3,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 4,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 5,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 6,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 7,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 8,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 9,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 10,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 11,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 12,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 13,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 14,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 15,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 16,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 17,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 18,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 19,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 20,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 21,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 22,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 23,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 24,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "for_Rents",
                keyColumn: "Id",
                keyValue: 25,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 1,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 2,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 3,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 4,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 5,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 6,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 7,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 8,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 9,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 10,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 11,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 12,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 13,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 14,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 15,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 16,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 17,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 18,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 19,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 20,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 21,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 22,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 23,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 24,
                column: "DetailedDescription",
                value: "");

            migrationBuilder.UpdateData(
                table: "services",
                keyColumn: "Id",
                keyValue: 25,
                column: "DetailedDescription",
                value: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DetailedDescription",
                table: "services");

            migrationBuilder.DropColumn(
                name: "DetailedDescription",
                table: "for_Rents");
        }
    }
}
