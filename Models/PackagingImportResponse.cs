namespace Backend.Models;

using Backend.Entities;

public class PackagingImportResponse(PackagingImport packagingImport)
{
    public int Id { get; set; } = packagingImport.Id;
    public int PackagingMaterialId { get; set; } = packagingImport.PackagingMaterialId;
    public PackagingImportReason ImportReason { get; set; } = packagingImport.ImportReason;
    public int? SupplierId { get; set; } = packagingImport.SupplierId;
    public int? ProductionBatchId { get; set; } = packagingImport.ProductionBatchId;
    public int Quantity { get; set; } = packagingImport.Quantity;
    public decimal ImportCost { get; set; } = packagingImport.ImportCost;
    public DateOnly ImportDate { get; set; } = packagingImport.ImportDate;
}