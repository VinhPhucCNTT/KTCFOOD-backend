namespace Backend.Models;

public class ProductionPlanRequest
{
    public int ProductId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public string Shift { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}