namespace Backend.Entities;

public class Product
{
    public int Id { get; set; }
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal StandardPrice { get; set; }
    public int PreservationDurationInDays { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<ProductionBatch> ProdBatches { get; } = [];
    public ICollection<BOM> BOMs { get; } = [];
    public ICollection<FinishedGoodsInventory> FinishedGoods { get; } = [];
    public ICollection<SalesOrderDetail> OrderDetails { get; } = [];
    public ICollection<ProductionPlan> ProductionPlans { get; } = [];
}