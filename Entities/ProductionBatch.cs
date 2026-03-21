namespace Backend.Entities;

public class ProductionBatch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public DateOnly ProductionDate { get; set; }
    public string Shift { get; set; } = "";
    public int PlannedQuantity { get; set; }
    public int ActualQuantity { get; set; }
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    public ICollection<ProductionLabor> Labors { get; } = [];
    public ICollection<MaterialExport> MatExports { get; } = [];
    public ICollection<FinishedGoodsInventory> FinishedGoods { get; } = [];
    public ICollection<PackagingExport> PackagingExports { get; } = [];
}