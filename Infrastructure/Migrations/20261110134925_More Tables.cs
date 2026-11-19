using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MoreTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employees_infos_infoId",
                table: "employees");

            migrationBuilder.DropIndex(
                name: "IX_employees_infoId",
                table: "employees");

            migrationBuilder.DropColumn(
                name: "infoId",
                table: "employees");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "infos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "customerComplaints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsReviewed = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resolved = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customerComplaints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_customerComplaints_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "imgs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImgData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageContentType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_imgs", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_infos_EmployeeId",
                table: "infos",
                column: "EmployeeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_customerComplaints_CustomerId",
                table: "customerComplaints",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_infos_employees_EmployeeId",
                table: "infos",
                column: "EmployeeId",
                principalTable: "employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_infos_employees_EmployeeId",
                table: "infos");

            migrationBuilder.DropTable(
                name: "customerComplaints");

            migrationBuilder.DropTable(
                name: "imgs");

            migrationBuilder.DropIndex(
                name: "IX_infos_EmployeeId",
                table: "infos");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "infos");

            migrationBuilder.AddColumn<int>(
                name: "infoId",
                table: "employees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_employees_infoId",
                table: "employees",
                column: "infoId");

            migrationBuilder.AddForeignKey(
                name: "FK_employees_infos_infoId",
                table: "employees",
                column: "infoId",
                principalTable: "infos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
