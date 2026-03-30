namespace Backend.Models;

using Backend.Entities;

public class ProductionLaborResponse(ProductionLabor productionLabor)
{
    public int Id { get; set; } = productionLabor.Id;
    public int ProductionBatchId { get; set; } = productionLabor.ProductionBatchId;
    public int WorkerCount { get; set; } = productionLabor.WorkerCount;
    public DateOnly WorkDate { get; set; } = productionLabor.WorkDate;
    public string Note { get; set; } = productionLabor.Note;
}