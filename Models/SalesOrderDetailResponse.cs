namespace Backend.Models;

using Backend.Entities;

public class SalesOrderDetailResponse(SalesOrderDetail salesOrderDetail)
{
    public int Id { get; set; } = salesOrderDetail.Id;
    public int SalesOrderId { get; set; } = salesOrderDetail.SalesOrderId;
    public int ProductId { get; set; } = salesOrderDetail.ProductId;
    public int Quantity { get; set; } = salesOrderDetail.Quantity;
    public decimal Price { get; set; } = salesOrderDetail.Price;
}