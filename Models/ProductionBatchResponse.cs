using Backend.Entities;

namespace Backend.Models;

public class ProductionBatchResponse(ProductionBatch batch)
{
    public int Id { get; set; } = batch.Id;
    public int ProductId { get; set; } = batch.ProductId;
    public DateOnly? ProductionDate { get; set; } = batch.ProductionDate;
    public int ProductionPlanId { get; set; } = batch.ProductionPlanId;
    public string Shift { get; set; } = batch.Shift;
    public int PlannedQuantity { get; set; } = batch.PlannedQuantity;
    public int ActualQuantity { get; set; } = batch.ActualQuantity;
    public DateTime CreatedAt { get; set; } = batch.CreatedAt;
    public Entities.ProductionBatchStatus Status { get; set; } = batch.Status;
    public DateTime? CanceledAt { get; set; } = batch.CanceledAt;
    public string? CancelReason { get; set; } = batch.CancelReason;
}