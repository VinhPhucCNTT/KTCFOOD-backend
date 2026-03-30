namespace Backend.Models;

using Backend.Entities;

public class SalesOrderResponse(SalesOrder salesOrder)
{
    public int Id { get; set; } = salesOrder.Id;
    public int CustomerId { get; set; } = salesOrder.CustomerId;
    public DateOnly OrderDate { get; set; } = salesOrder.OrderDate;
    public DateOnly DeliveryDate { get; set; } = salesOrder.DeliveryDate;
    public string Status { get; set; } = salesOrder.Status;
}