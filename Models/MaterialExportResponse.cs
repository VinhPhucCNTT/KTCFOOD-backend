namespace Backend.Models;

using Backend.Entities;

public class MaterialExportResponse(MaterialExport materialExport)
{
    public int Id { get; set; } = materialExport.Id;
    public int MaterialId { get; set; } = materialExport.MaterialId;
    public int ProductionBatchId { get; set; } = materialExport.ProductionBatchId;
    public decimal Quantity { get; set; } = materialExport.Quantity;
    public DateOnly ExportDate { get; set; } = materialExport.ExportDate;
}