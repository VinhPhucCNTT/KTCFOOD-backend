namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface ISalesService
{
    Task<SalesOrderResponse> CreateOrderAsync(int productId, SalesOrderRequest request);
    Task<SalesOrderResponse?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request);
    Task<bool> DeleteSaleOrderAsync(int orderId);

    Task<FinishedGoodExportResponse> CreateGoodsExport(FinishedGoodExportRequest request);
    Task<bool> DeleteGoodsExport(int goodsExportId);
}