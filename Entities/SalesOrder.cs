namespace Backend.Entities;

public class SalesOrder
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateOnly OrderDate { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public string Status { get; set; } = "";

    public ICollection<SalesOrderDetail> OrderDetails { get; } = [];
    public ICollection<FinishedGoodsExport> FinishedGoodExports { get; } = [];
}