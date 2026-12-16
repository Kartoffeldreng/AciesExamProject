using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AciesExamProject.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeOrderAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PostalCodeId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StreetAddress",
                table: "Orders",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PostalCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostalCodes", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PostalCodeId",
                table: "Orders",
                column: "PostalCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PostalCodes_ZipCode",
                table: "PostalCodes",
                column: "ZipCode",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_PostalCodes_PostalCodeId",
                table: "Orders",
                column: "PostalCodeId",
                principalTable: "PostalCodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_PostalCodes_PostalCodeId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "PostalCodes");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PostalCodeId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PostalCodeId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "StreetAddress",
                table: "Orders");
        }
    }
}
