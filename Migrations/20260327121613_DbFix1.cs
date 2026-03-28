using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinishedGoodsInventories_ProductionBatches_BatchesId",
                table: "FinishedGoodsInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialExports_ProductionBatches_BatchId",
                table: "MaterialExports");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "ProductionLabors");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "PackagingExports");

            migrationBuilder.DropColumn(
                name: "PackageId",
                table: "PackagingExports");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "MaterialImports");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "FinishedGoodsInventories");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "FinishedGoodsExports");

            migrationBuilder.RenameColumn(
                name: "PackageId",
                table: "PackagingImports",
                newName: "ImportReason");

            migrationBuilder.RenameColumn(
                name: "BatchId",
                table: "MaterialExports",
                newName: "ProductionBatchId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialExports_BatchId",
                table: "MaterialExports",
                newName: "IX_MaterialExports_ProductionBatchId");

            migrationBuilder.RenameColumn(
                name: "BatchesId",
                table: "FinishedGoodsInventories",
                newName: "ProductionBatchId");

            migrationBuilder.RenameIndex(
                name: "IX_FinishedGoodsInventories_BatchesId",
                table: "FinishedGoodsInventories",
                newName: "IX_FinishedGoodsInventories_ProductionBatchId");

            migrationBuilder.AddColumn<int>(
                name: "ProductionBatchId",
                table: "PackagingImports",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PackagingImports_ProductionBatchId",
                table: "PackagingImports",
                column: "ProductionBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinishedGoodsInventories_ProductionBatches_ProductionBatchId",
                table: "FinishedGoodsInventories",
                column: "ProductionBatchId",
                principalTable: "ProductionBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialExports_ProductionBatches_ProductionBatchId",
                table: "MaterialExports",
                column: "ProductionBatchId",
                principalTable: "ProductionBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PackagingImports_ProductionBatches_ProductionBatchId",
                table: "PackagingImports",
                column: "ProductionBatchId",
                principalTable: "ProductionBatches",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinishedGoodsInventories_ProductionBatches_ProductionBatchId",
                table: "FinishedGoodsInventories");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialExports_ProductionBatches_ProductionBatchId",
                table: "MaterialExports");

            migrationBuilder.DropForeignKey(
                name: "FK_PackagingImports_ProductionBatches_ProductionBatchId",
                table: "PackagingImports");

            migrationBuilder.DropIndex(
                name: "IX_PackagingImports_ProductionBatchId",
                table: "PackagingImports");

            migrationBuilder.DropColumn(
                name: "ProductionBatchId",
                table: "PackagingImports");

            migrationBuilder.RenameColumn(
                name: "ImportReason",
                table: "PackagingImports",
                newName: "PackageId");

            migrationBuilder.RenameColumn(
                name: "ProductionBatchId",
                table: "MaterialExports",
                newName: "BatchId");

            migrationBuilder.RenameIndex(
                name: "IX_MaterialExports_ProductionBatchId",
                table: "MaterialExports",
                newName: "IX_MaterialExports_BatchId");

            migrationBuilder.RenameColumn(
                name: "ProductionBatchId",
                table: "FinishedGoodsInventories",
                newName: "BatchesId");

            migrationBuilder.RenameIndex(
                name: "IX_FinishedGoodsInventories_ProductionBatchId",
                table: "FinishedGoodsInventories",
                newName: "IX_FinishedGoodsInventories_BatchesId");

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "ProductionLabors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "PackagingExports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PackageId",
                table: "PackagingExports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "MaterialImports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "FinishedGoodsInventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "FinishedGoodsExports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_FinishedGoodsInventories_ProductionBatches_BatchesId",
                table: "FinishedGoodsInventories",
                column: "BatchesId",
                principalTable: "ProductionBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialExports_ProductionBatches_BatchId",
                table: "MaterialExports",
                column: "BatchId",
                principalTable: "ProductionBatches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
