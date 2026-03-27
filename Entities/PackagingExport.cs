namespace Backend.Entities;

public class PackagingExport
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public PackagingMaterial PackagingMaterial { get; set; } = null!;
    public int BatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;
    public decimal Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}