namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface ISalesService
{
    Task<SalesOrderResponse?> GetSalesOrderByIdAsync(int orderId);
    Task<QueryResponse<SalesOrderResponse>> QuerySalesOrdersAsync(QuerySpecification<SalesOrder> spec);
    Task<SalesOrderResponse?> CreateOrderAsync(SalesOrderRequest request);
    Task<SalesOrderResponse?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request);
    Task<bool> DeleteSaleOrderAsync(int orderId);

    Task<OrderDetailResponse?> GetOrderDetailByIdAsync(int orderDetailId);
    Task<QueryResponse<OrderDetailResponse>?> GetOrderDetailsByOrderAsync(int orderId, PagingRequest spec);
    Task<List<OrderDetailResponse>?> AddOrUpdateOrderDetailsAsync(int orderId, List<OrderDetailRequest> request);

    Task<FinishedGoodsExportResponse?> GetFinishedGoodsExportByIdAsync(int goodsExportId);
    Task<QueryResponse<FinishedGoodsExportResponse>> QueryFinishedGoodsExportsAsync(QuerySpecification<FinishedGoodsExport> spec);
    Task<FinishedGoodsExportResponse?> CreateGoodsExportAsync(FinishedGoodsExportRequest request);
    Task<bool> DeleteGoodsExportAsync(int goodsExportId);

    Task<SupplierResponse?> GetSupplierByIdAsync(int supplierId);
    Task<QueryResponse<SupplierResponse>> QuerySuppliersAsync(QuerySpecification<Supplier> spec);
    Task<SupplierResponse?> AddSupplierAsync(SupplierRequest request);
    Task<SupplierResponse?> UpdateSupplierAsync(int supplierId, SupplierRequest request);
    Task<bool> DeleteSupplierAsync(int supplierId);

    Task<Customer?> GetCustomerByIdAsync(int customerId);
    Task<QueryResponse<Customer>> QueryCustomersAsync(QuerySpecification<Customer> spec);
    Task<Customer?> AddCustomerAsync(CustomerRequest request);
    Task<Customer?> UpdateCustomerAsync(int customerId, CustomerRequest request);
    Task<bool> DeleteCustomerAsync(int customerId);
}