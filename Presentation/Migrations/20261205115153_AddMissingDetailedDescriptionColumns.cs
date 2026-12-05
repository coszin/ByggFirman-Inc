using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingDetailedDescriptionColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'dbo.services', N'DetailedDescription') IS NULL
BEGIN
    ALTER TABLE [dbo].[services]
    ADD [DetailedDescription] nvarchar(max) NOT NULL
        CONSTRAINT [DF_services_DetailedDescription] DEFAULT(N'');
END;

IF COL_LENGTH(N'dbo.for_Rents', N'DetailedDescription') IS NULL
BEGIN
    ALTER TABLE [dbo].[for_Rents]
    ADD [DetailedDescription] nvarchar(max) NOT NULL
        CONSTRAINT [DF_for_Rents_DetailedDescription] DEFAULT(N'');
END;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH(N'dbo.services', N'DetailedDescription') IS NOT NULL
    ALTER TABLE [dbo].[services] DROP COLUMN [DetailedDescription];

IF COL_LENGTH(N'dbo.for_Rents', N'DetailedDescription') IS NOT NULL
    ALTER TABLE [dbo].[for_Rents] DROP COLUMN [DetailedDescription];");
        }
    }
}
