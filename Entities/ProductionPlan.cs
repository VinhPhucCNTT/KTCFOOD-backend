namespace Backend.Entities;

public class ProductionPlan
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int PlannedQuantity { get; set; }
    public string Shift { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = ""; // Waiting, Executing, Finished
}