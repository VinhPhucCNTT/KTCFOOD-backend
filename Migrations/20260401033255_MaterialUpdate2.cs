using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class MaterialUpdate2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvgPrice",
                table: "Materials");

            migrationBuilder.AddColumn<decimal>(
                name: "ImportCost",
                table: "PackagingImports",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImportCost",
                table: "PackagingImports");

            migrationBuilder.AddColumn<decimal>(
                name: "AvgPrice",
                table: "Materials",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
