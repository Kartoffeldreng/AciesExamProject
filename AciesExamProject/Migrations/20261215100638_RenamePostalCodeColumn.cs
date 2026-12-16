using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AciesExamProject.Migrations
{
    /// <inheritdoc />
    public partial class RenamePostalCodeColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'dbo.PostalCodes', N'Code') IS NOT NULL
                   AND COL_LENGTH(N'dbo.PostalCodes', N'ZipCode') IS NULL
                BEGIN
                    EXEC sp_rename N'dbo.PostalCodes.Code', N'ZipCode', N'COLUMN';
                END;

                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_PostalCodes_Code'
                      AND object_id = OBJECT_ID(N'dbo.PostalCodes'))
                   AND NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_PostalCodes_ZipCode'
                      AND object_id = OBJECT_ID(N'dbo.PostalCodes'))
                BEGIN
                    EXEC sp_rename
                        N'dbo.PostalCodes.IX_PostalCodes_Code',
                        N'IX_PostalCodes_ZipCode',
                        N'INDEX';
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'dbo.PostalCodes', N'ZipCode') IS NOT NULL
                   AND COL_LENGTH(N'dbo.PostalCodes', N'Code') IS NULL
                BEGIN
                    EXEC sp_rename N'dbo.PostalCodes.ZipCode', N'Code', N'COLUMN';
                END;

                IF EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_PostalCodes_ZipCode'
                      AND object_id = OBJECT_ID(N'dbo.PostalCodes'))
                   AND NOT EXISTS (
                    SELECT 1
                    FROM sys.indexes
                    WHERE name = N'IX_PostalCodes_Code'
                      AND object_id = OBJECT_ID(N'dbo.PostalCodes'))
                BEGIN
                    EXEC sp_rename
                        N'dbo.PostalCodes.IX_PostalCodes_ZipCode',
                        N'IX_PostalCodes_Code',
                        N'INDEX';
                END;
                """);
        }
    }
}
