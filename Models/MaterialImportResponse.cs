namespace Backend.Models;

using Backend.Entities;

public class MaterialImportResponse(MaterialImport materialImport)
{
    public int Id { get; set; } = materialImport.Id;
    public int MaterialId { get; set; } = materialImport.MaterialId;
    public MaterialImportReason ImportReason { get; set; } = materialImport.ImportReason;
    public int? SupplierId { get; set; } = materialImport.SupplierId;
    public int? ProductionBatchId { get; set; } = materialImport.ProductionBatchId;
    public decimal Quantity { get; set; } = materialImport.Quantity;
    public decimal ImportCost { get; set; } = materialImport.ImportCost;
    public DateOnly ImportDate { get; set; } = materialImport.ImportDate;
    public string Status { get; set; } = materialImport.Status;
}