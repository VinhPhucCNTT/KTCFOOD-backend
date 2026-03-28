namespace Backend.Entities;

public enum MaterialImportReason
{
    Purchased = 0, // SupplierId
    BatchCanceled = 1, // BatchId
    InventoryAdjustment = 2, // None
}

public class MaterialImport
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public MaterialImportReason ImportReason { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public int? ProductionBatchId { get; set; }
    public ProductionBatch? ProductionBatch { get; set; }
    public decimal Quantity { get; set; }
    public decimal ImportCost { get; set; }
    public DateOnly ImportDate { get; set; }
    public string Status { get; set; } = "";
}