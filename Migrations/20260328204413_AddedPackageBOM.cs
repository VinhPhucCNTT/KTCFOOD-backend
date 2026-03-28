using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddedPackageBOM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BOMs_Materials_MaterialId",
                table: "BOMs");

            migrationBuilder.AlterColumn<int>(
                name: "MaterialId",
                table: "BOMs",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsMaterial",
                table: "BOMs",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PackagingMaterialId",
                table: "BOMs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BOMs_PackagingMaterialId",
                table: "BOMs",
                column: "PackagingMaterialId");

            migrationBuilder.AddForeignKey(
                name: "FK_BOMs_Materials_MaterialId",
                table: "BOMs",
                column: "MaterialId",
                principalTable: "Materials",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BOMs_PackagingMaterials_PackagingMaterialId",
                table: "BOMs",
                column: "PackagingMaterialId",
                principalTable: "PackagingMaterials",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BOMs_Materials_MaterialId",
                table: "BOMs");

            migrationBuilder.DropForeignKey(
                name: "FK_BOMs_PackagingMaterials_PackagingMaterialId",
                table: "BOMs");

            migrationBuilder.DropIndex(
                name: "IX_BOMs_PackagingMaterialId",
                table: "BOMs");

            migrationBuilder.DropColumn(
                name: "IsMaterial",
                table: "BOMs");

            migrationBuilder.DropColumn(
                name: "PackagingMaterialId",
                table: "BOMs");

            migrationBuilder.AlterColumn<int>(
                name: "MaterialId",
                table: "BOMs",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BOMs_Materials_MaterialId",
                table: "BOMs",
                column: "MaterialId",
                principalTable: "Materials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
