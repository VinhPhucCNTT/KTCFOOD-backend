namespace Backend.Models;

public class ProductionBatchDto
{
    public int ProductId { get; set; }
    public DateOnly ProductionDate { get; set; }
    public string Shift { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
}