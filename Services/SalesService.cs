using Backend.Entities;
using Backend.Models;

namespace Backend.Services;

public class SalesService : ISalesService
{
    public Task<FinishedGoodExportResponse> CreateGoodsExport(FinishedGoodExportRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<SalesOrder> CreateOrderAsync(int productId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteGoodsExport(int goodsExportId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteSaleOrderAsync(int orderId)
    {
        throw new NotImplementedException();
    }

    public Task<SalesOrder?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }

    Task<SalesOrderResponse> ISalesService.CreateOrderAsync(int productId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }

    Task<SalesOrderResponse?> ISalesService.UpdateSaleOrderAsync(int orderId, SalesOrderRequest request)
    {
        throw new NotImplementedException();
    }
}