using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init_after_restructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerDocuments_customers_CustomerId",
                table: "CustomerDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerDocuments_documents_DocumentId",
                table: "CustomerDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_customers_companies_CompanyID",
                table: "customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CustomerDocuments",
                table: "CustomerDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_companies",
                table: "companies");

            migrationBuilder.RenameTable(
                name: "CustomerDocuments",
                newName: "customerDocuments");

            migrationBuilder.RenameTable(
                name: "companies",
                newName: "Companies");

            migrationBuilder.RenameIndex(
                name: "IX_CustomerDocuments_DocumentId",
                table: "customerDocuments",
                newName: "IX_customerDocuments_DocumentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_customerDocuments",
                table: "customerDocuments",
                columns: new[] { "CustomerId", "DocumentId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Companies",
                table: "Companies",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_customerDocuments_customers_CustomerId",
                table: "customerDocuments",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_customerDocuments_documents_DocumentId",
                table: "customerDocuments",
                column: "DocumentId",
                principalTable: "documents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_customers_Companies_CompanyID",
                table: "customers",
                column: "CompanyID",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_customerDocuments_customers_CustomerId",
                table: "customerDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_customerDocuments_documents_DocumentId",
                table: "customerDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_customers_Companies_CompanyID",
                table: "customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_customerDocuments",
                table: "customerDocuments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Companies",
                table: "Companies");

            migrationBuilder.RenameTable(
                name: "customerDocuments",
                newName: "CustomerDocuments");

            migrationBuilder.RenameTable(
                name: "Companies",
                newName: "companies");

            migrationBuilder.RenameIndex(
                name: "IX_customerDocuments_DocumentId",
                table: "CustomerDocuments",
                newName: "IX_CustomerDocuments_DocumentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CustomerDocuments",
                table: "CustomerDocuments",
                columns: new[] { "CustomerId", "DocumentId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_companies",
                table: "companies",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerDocuments_customers_CustomerId",
                table: "CustomerDocuments",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerDocuments_documents_DocumentId",
                table: "CustomerDocuments",
                column: "DocumentId",
                principalTable: "documents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_customers_companies_CompanyID",
                table: "customers",
                column: "CompanyID",
                principalTable: "companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
