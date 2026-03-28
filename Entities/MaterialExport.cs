namespace Backend.Entities;

public class MaterialExport
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public int ProductionBatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;
    public decimal Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}