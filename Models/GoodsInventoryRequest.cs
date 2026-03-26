namespace Backend.Models;

public class GoodsInventoryRequest
{
    public int Quantity { get; set; }
    public DateOnly ProductionDate { get; set; }
    public DateOnly PreservationEndDate { get; set; }
}