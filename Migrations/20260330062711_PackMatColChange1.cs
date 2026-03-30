using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class PackMatColChange1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "PackagingMaterials");

            migrationBuilder.RenameColumn(
                name: "CorrespondingUnit",
                table: "PackagingMaterials",
                newName: "Unit");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Unit",
                table: "PackagingMaterials",
                newName: "CorrespondingUnit");

            migrationBuilder.AddColumn<decimal>(
                name: "StockQuantity",
                table: "PackagingMaterials",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
