namespace Backend.Entities;

public enum ProductionPlanStatus
{
    Drafted = 0,
    InProgress = 1,
    Finished = 2,
}

public class ProductionPlan
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public ProductionPlanStatus Status { get; set; }
    public int PlannedQuantity { get; set; }
    public string Shift { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public ICollection<ProductionBatch> ProductionBatches { get; } = [];
}