using Backend.Entities;

namespace Backend.Models;

public class FinishedGoodsInventoryResponse(FinishedGoodsInventory inventory)
{
    public int Id { get; set; } = inventory.Id;
    public int ProductId { get; set; } = inventory.ProductId;
    public int ProductionBatchId { get; set; } = inventory.ProductionBatchId;
    public int Quantity { get; set; } = inventory.Quantity;
    public DateOnly ProductionDate { get; set; } = inventory.ProductionDate;
    public DateOnly PreservationEndDate { get; set; } = inventory.PreservationEndDate;
}