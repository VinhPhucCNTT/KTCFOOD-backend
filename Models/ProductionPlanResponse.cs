using Backend.Entities;

namespace Backend.Models;

public class ProductionPlanResponse(ProductionPlan plan)
{
    public int Id { get; set; } = plan.Id;
    public int ProductId { get; set; } = plan.ProductId;
    public Entities.ProductionPlanStatus Status { get; set; } = plan.Status;
    public int PlannedQuantity { get; set; } = plan.PlannedQuantity;
    public string Shift { get; set; } = plan.Shift;
    public DateTime StartDate { get; set; } = plan.StartDate;
    public DateTime EndDate { get; set; } = plan.EndDate;
}