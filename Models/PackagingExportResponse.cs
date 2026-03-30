namespace Backend.Models;

using Backend.Entities;

public class PackagingExportResponse(PackagingExport packagingExport)
{
    public int Id { get; set; } = packagingExport.Id;
    public int PackagingMaterialId { get; set; } = packagingExport.PackagingMaterialId;
    public int ProductionBatchId { get; set; } = packagingExport.ProductionBatchId;
    public int Quantity { get; set; } = packagingExport.Quantity;
    public DateOnly ExportDate { get; set; } = packagingExport.ExportDate;
}