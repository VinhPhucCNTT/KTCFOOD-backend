namespace Backend.Models;

public class ProductionBatchDto
{
    public DateOnly ProductionDate { get; set; }
    public string Shift { get; set; } = "";
    public int PlannedQuantity { get; set; }
}