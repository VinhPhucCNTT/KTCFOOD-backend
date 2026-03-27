namespace Backend.Entities;

public class SalesOrderDetail
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
}