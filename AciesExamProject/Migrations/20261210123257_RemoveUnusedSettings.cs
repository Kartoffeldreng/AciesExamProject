using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AciesExamProject.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUnusedSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowRotateGeometryOverMaxHeight",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "HeightWidthFactor",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "HeightWidthFactorSingleElement",
                table: "Settings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AllowRotateGeometryOverMaxHeight",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "HeightWidthFactor",
                table: "Settings",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "HeightWidthFactorSingleElement",
                table: "Settings",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
