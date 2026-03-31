namespace Backend.Entities;

public enum PackagingImportReason
{
    Purchased = 0, // SupplierId
    BatchCanceled = 1, // BatchId
    InventoryAdjustment = 2, // None
}

public class PackagingImport
{
    public int Id { get; set; }
    public int PackagingMaterialId { get; set; }
    public PackagingMaterial PackagingMaterial { get; set; } = null!;
    public PackagingImportReason ImportReason { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; } = null!;
    public int? ProductionBatchId { get; set; }
    public ProductionBatch? ProductionBatch { get; set; }
    public int Quantity { get; set; }
    public decimal ImportCost { get; set; }
    public DateOnly ImportDate { get; set; }
}