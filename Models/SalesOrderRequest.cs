namespace Backend.Models;

public class SalesOrderRequest
{
    public int CustomerId { get; set; }
    public DateOnly OrderDate { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public string Status { get; set; } = "";
    public class Details
    {
        public decimal Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Note { get; set; }
    }
}