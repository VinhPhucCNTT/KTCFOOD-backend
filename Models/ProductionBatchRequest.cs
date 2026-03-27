namespace Backend.Models;

public class ProductionBatchRequest
{
    public DateOnly ProductionDate { get; set; }
    public string Shift { get; set; } = "";
    public decimal PlannedQuantity { get; set; }
}