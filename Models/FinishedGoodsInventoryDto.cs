namespace Backend.Models;

public class FinishedGoodsInventoryDto
{
    public int ProductId { get; set; }
    public int BatchId { get; set; }
    public int Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly PreservationEndDate { get; set; }
}