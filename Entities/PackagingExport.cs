namespace Backend.Entities;

public class PackagingExport
{
    public int Id { get; set; }
    public int PackagingMaterialId { get; set; }
    public PackagingMaterial PackagingMaterial { get; set; } = null!;
    public int ProductionBatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;
    public int Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}