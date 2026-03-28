using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities;

public class FinishedGoodsInventory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int ProductionBatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;
    public int Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly PreservationEndDate { get; set; }
}