using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ServiceAndProductSeedUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_documents_for_Rents_For_RentId",
                table: "documents");

            migrationBuilder.DropForeignKey(
                name: "FK_documents_services_ServiceId",
                table: "documents");

            migrationBuilder.AlterColumn<int>(
                name: "ServiceId",
                table: "documents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "For_RentId",
                table: "documents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_documents_for_Rents_For_RentId",
                table: "documents",
                column: "For_RentId",
                principalTable: "for_Rents",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_documents_services_ServiceId",
                table: "documents",
                column: "ServiceId",
                principalTable: "services",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_documents_for_Rents_For_RentId",
                table: "documents");

            migrationBuilder.DropForeignKey(
                name: "FK_documents_services_ServiceId",
                table: "documents");

            migrationBuilder.AlterColumn<int>(
                name: "ServiceId",
                table: "documents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "For_RentId",
                table: "documents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_documents_for_Rents_For_RentId",
                table: "documents",
                column: "For_RentId",
                principalTable: "for_Rents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_documents_services_ServiceId",
                table: "documents",
                column: "ServiceId",
                principalTable: "services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
