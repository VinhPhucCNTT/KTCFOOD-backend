using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class MajorDBChanges1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialImports_Suppliers_SupplierId",
                table: "MaterialImports");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "SalesOrderDetails");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "ProductionPlans",
                newName: "Shift");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "MaterialImports",
                newName: "ImportCost");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "SalesOrderDetails",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "ProductionPlans",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<decimal>(
                name: "PlannedQuantity",
                table: "ProductionPlans",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "ProductionPlans",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "ProductionBatches",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ProductionDate",
                table: "ProductionBatches",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<decimal>(
                name: "PlannedQuantity",
                table: "ProductionBatches",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "ActualQuantity",
                table: "ProductionBatches",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "ProductionBatches",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "CanceledAt",
                table: "ProductionBatches",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "StockQuantity",
                table: "PackagingMaterials",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "PackagingImports",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "PackagingImports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "PackagingExports",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Materials",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                table: "Materials",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<int>(
                name: "SupplierId",
                table: "MaterialImports",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "MaterialImports",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "BatchId",
                table: "MaterialImports",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ImportReason",
                table: "MaterialImports",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProductionBatchId",
                table: "MaterialImports",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "MaterialExports",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "FinishedGoodsInventories",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "FinishedGoodsExports",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "QuantityPerUnit",
                table: "BOMs",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PackagingImports_SupplierId",
                table: "PackagingImports",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialImports_ProductionBatchId",
                table: "MaterialImports",
                column: "ProductionBatchId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialImports_ProductionBatches_ProductionBatchId",
                table: "MaterialImports",
                column: "ProductionBatchId",
                principalTable: "ProductionBatches",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialImports_Suppliers_SupplierId",
                table: "MaterialImports",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PackagingImports_Suppliers_SupplierId",
                table: "PackagingImports",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaterialImports_ProductionBatches_ProductionBatchId",
                table: "MaterialImports");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialImports_Suppliers_SupplierId",
                table: "MaterialImports");

            migrationBuilder.DropForeignKey(
                name: "FK_PackagingImports_Suppliers_SupplierId",
                table: "PackagingImports");

            migrationBuilder.DropIndex(
                name: "IX_PackagingImports_SupplierId",
                table: "PackagingImports");

            migrationBuilder.DropIndex(
                name: "IX_MaterialImports_ProductionBatchId",
                table: "MaterialImports");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "ProductionBatches");

            migrationBuilder.DropColumn(
                name: "CanceledAt",
                table: "ProductionBatches");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "PackagingImports");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "MaterialImports");

            migrationBuilder.DropColumn(
                name: "ImportReason",
                table: "MaterialImports");

            migrationBuilder.DropColumn(
                name: "ProductionBatchId",
                table: "MaterialImports");

            migrationBuilder.RenameColumn(
                name: "Shift",
                table: "ProductionPlans",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "ImportCost",
                table: "MaterialImports",
                newName: "Price");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "SalesOrderDetails",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "SalesOrderDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "ProductionPlans",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<int>(
                name: "PlannedQuantity",
                table: "ProductionPlans",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "ProductionPlans",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "ProductionBatches",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "ProductionDate",
                table: "ProductionBatches",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PlannedQuantity",
                table: "ProductionBatches",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "ActualQuantity",
                table: "ProductionBatches",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "StockQuantity",
                table: "PackagingMaterials",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "PackagingImports",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "PackagingExports",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "SupplierId",
                table: "MaterialImports",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "MaterialImports",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "MaterialExports",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "FinishedGoodsInventories",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "FinishedGoodsExports",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "QuantityPerUnit",
                table: "BOMs",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialImports_Suppliers_SupplierId",
                table: "MaterialImports",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
