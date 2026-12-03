using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityAndShifts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "employees",
                keyColumn: "Id",
                keyValue: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "employees",
                columns: new[] { "Id", "AspNetUser_Id", "DepartmentId", "Description", "HourlyWage", "RecrutmentDay" },
                values: new object[,]
                {
                    { 1, "employee-user-001", 1, "Sales employee", 185.00m, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "employee-user-002", 2, "HR employee", 210.00m, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "employee-user-003", 3, "Construction employee", 220.00m, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "employee-user-004", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "employee-user-005", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "employee-user-006", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 6, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "employee-user-007", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, "employee-user-008", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "employee-user-009", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 9, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, "employee-user-010", 3, "Construction employee", 200.00m, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }
    }
}
