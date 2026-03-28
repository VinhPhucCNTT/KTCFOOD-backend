namespace Backend.Models;

public class GoodsInventoryCreateRequest
{
    public int ProductId { get; set; }
    public int ProductionBatchId { get; set; }
    public int Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly PreservationEndDate { get; set; }
}