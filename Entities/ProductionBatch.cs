namespace Backend.Entities;

public enum ProductionBatchStatus
{
    Planned = 0,
    InProgress = 1,
    Finished = 2,
    Canceled = 3,
}

public class ProductionBatch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public DateOnly? ProductionDate { get; set; }
    public int ProductionPlanId { get; set; }
    public ProductionPlan ProductionPlan { get; set; } = null!;
    public string Shift { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public ProductionBatchStatus Status { get; set; }
    public DateTime? CanceledAt { get; set; }
    public string? CancelReason { get; set; } = "";

    public ICollection<ProductionLabor> Labors { get; } = [];
    public ICollection<MaterialExport> MatExports { get; } = [];
    public ICollection<MaterialImport> MatImports { get; } = [];
    public ICollection<FinishedGoodsInventory> FinishedGoods { get; } = [];
    public ICollection<PackagingExport> PackagingExports { get; } = [];
    public ICollection<PackagingImport> PackagingImports { get; } = [];
}