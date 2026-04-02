namespace Backend.Models;

public class ProductionLaborRequest
{
    public int Id { get; set; }
    public int ProductionBatchId { get; set; }
    public int WorkerCount { get; set; }
    public DateOnly WorkDate { get; set; }
    public string Note { get; set; } = "";
}