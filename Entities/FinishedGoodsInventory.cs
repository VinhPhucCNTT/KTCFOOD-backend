namespace Backend.Entities;

public class FinishedGoodsInventory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int BatchId { get; set; }
    public ProductionBatch Batches { get; set; } = null!;
    public decimal Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly PreservationEndDate { get; set; }
}