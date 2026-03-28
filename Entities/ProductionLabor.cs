namespace Backend.Entities;

public class ProductionLabor
{
    public int Id { get; set; }
    public int ProductionBatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;
    public int WorkerCount { get; set; }
    public DateOnly WorkDate { get; set; }
    public string Note { get; set; } = "";
}