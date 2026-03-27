using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public class SalesService : ISalesService
{
    public Task<SalesOrder> CreateOrderAsync(int productId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<SalesOrder?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }
}