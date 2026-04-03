namespace Backend.Models;

public class SalesOrderRequest
{
    public int CustomerId { get; set; }
    public DateOnly OrderDate { get; set; }
    public DateOnly DeliveryDate { get; set; }
    public string Status { get; set; } = "";
}