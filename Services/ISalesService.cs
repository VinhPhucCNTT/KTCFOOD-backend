namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface ISalesService
{
    Task<SalesOrder> CreateOrderAsync(int productId, SalesOrderRequest request);
    Task<SalesOrder?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request);

    // Manages: FinishedGoodsExport, SalesOrder, SalesOrderDetails
}