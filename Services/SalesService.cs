namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class SalesService(AppDbContext context, IInventoryService inventoryService) : ISalesService
{
    private async Task<bool> TrySaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return false;
        }
        return true;
    }

    // [SALES ORDERS]

    public async Task<SalesOrderResponse?> GetSalesOrderByIdAsync(int orderId)
    {
        var order = await context.SalesOrders.FirstOrDefaultAsync(o => o.Id == orderId);
        return order is null ? null : new SalesOrderResponse(order);
    }

    public async Task<QueryResponse<SalesOrderResponse>> QuerySalesOrdersAsync(QuerySpecification<SalesOrder> spec)
    {
        var results = await QueryResponse<SalesOrderResponse>.CreateAsync(context.SalesOrders, spec, o => new SalesOrderResponse(o));
        return results;
    }

    public async Task<SalesOrderResponse?> CreateOrderAsync(SalesOrderRequest request)
    {
        if (!await context.Customers.AnyAsync(c => c.Id == request.CustomerId))
            return null;

        var order = new SalesOrder
        {
            CustomerId = request.CustomerId,
            OrderDate = request.OrderDate,
            DeliveryDate = request.DeliveryDate,
            Status = request.Status
        };

        context.SalesOrders.Add(order);
        if (!await TrySaveChangesAsync())
            return null;

        return new SalesOrderResponse(order);
    }

    public async Task<SalesOrderResponse?> UpdateSaleOrderAsync(int orderId, SalesOrderRequest request)
    {
        var order = await context.SalesOrders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null)
            return null;

        order.CustomerId = request.CustomerId;
        order.OrderDate = request.OrderDate;
        order.DeliveryDate = request.DeliveryDate;
        order.Status = request.Status;

        if (!await TrySaveChangesAsync())
            return null;

        return new SalesOrderResponse(order);
    }

    public async Task<bool> DeleteSaleOrderAsync(int orderId)
    {
        var order = await context.SalesOrders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order is null)
            return false;

        context.SalesOrders.Remove(order);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    // [SALES ORDER DETAILS]

    public async Task<OrderDetailResponse?> GetOrderDetailByIdAsync(int orderDetailId)
    {
        var detail = await context.SalesOrderDetails.FirstOrDefaultAsync(d => d.Id == orderDetailId);
        return detail is null ? null : new OrderDetailResponse(detail);
    }

    public async Task<QueryResponse<OrderDetailResponse>?> GetOrderDetailsByOrderAsync(int orderId, PagingRequest spec)
    {
        var orders = context.SalesOrderDetails.Where(d => d.SalesOrderId == orderId);
        var results = await QueryResponse<OrderDetailResponse>.CreateAsync(orders, spec, d => new OrderDetailResponse(d));
        return results;
    }

    public async Task<List<OrderDetailResponse>?> AddOrUpdateOrderDetailsAsync(int orderId, List<OrderDetailRequest> request)
    {
        if (!await context.SalesOrders.AnyAsync(o => o.Id == orderId))
            return null;

        var list = context.SalesOrderDetails.Where(d => d.SalesOrderId == orderId);
        var details = new List<SalesOrderDetail>();

        context.SalesOrderDetails.RemoveRange(list);
        foreach (var r in request)
        {
            if (r.Quantity < 0 || r.Price < 0)
                return null;

            var detail = new SalesOrderDetail
            {
                SalesOrderId = orderId,
                ProductId = r.ProductId,
                Quantity = r.Quantity,
                Price = r.Price
            };

            details.Add(detail);
        }

        context.SalesOrderDetails.AddRange(details);
        if (!await TrySaveChangesAsync())
            return null;

        var response = details.Select(d => new OrderDetailResponse(d)).ToList();
        return response;
    }

    // [FINISHED GOODS EXPORTS]

    public async Task<FinishedGoodsExportResponse?> GetFinishedGoodsExportByIdAsync(int goodsExportId)
    {
        var export = await context.FinishedGoodsExports.FirstOrDefaultAsync(e => e.Id == goodsExportId);
        return export is null ? null : new FinishedGoodsExportResponse(export);
    }

    public async Task<QueryResponse<FinishedGoodsExportResponse>> QueryFinishedGoodsExportsAsync(QuerySpecification<FinishedGoodsExport> spec)
    {
        var results = await QueryResponse<FinishedGoodsExportResponse>.CreateAsync(context.FinishedGoodsExports, spec, e => new FinishedGoodsExportResponse(e));
        return results;
    }

    public async Task<FinishedGoodsExportResponse?> CreateGoodsExportAsync(FinishedGoodsExportRequest request)
    {
        if (!await context.SalesOrders.AnyAsync(o => o.Id == request.SalesOrderId) ||
            !await context.Products.AnyAsync(p => p.Id == request.ProductId))
            return null;
        if (request.Quantity < 0)
            return null;

        var available = await inventoryService.GetTotalProductInventoryCountAsync(request.ProductId);
        if (available < request.Quantity)
            return null;

        var goodsExport = new FinishedGoodsExport
        {
            SalesOrderId = request.SalesOrderId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            ExportDate = request.ExportDate
        };

        context.FinishedGoodsExports.Add(goodsExport);
        if (!await TrySaveChangesAsync())
            return null;

        return new FinishedGoodsExportResponse(goodsExport);
    }

    public async Task<bool> DeleteGoodsExportAsync(int goodsExportId)
    {
        var export = await context.FinishedGoodsExports.FirstOrDefaultAsync(e => e.Id == goodsExportId);
        if (export is null)
            return false;

        context.FinishedGoodsExports.Remove(export);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    // [SUPPLIERS]

    public async Task<SupplierResponse?> GetSupplierByIdAsync(int supplierId)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == supplierId);
        return supplier is null ? null : new SupplierResponse(supplier);
    }

    public async Task<QueryResponse<SupplierResponse>> QuerySuppliersAsync(QuerySpecification<Supplier> spec)
    {
        var results = await QueryResponse<SupplierResponse>.CreateAsync(context.Suppliers, spec, s => new SupplierResponse(s));
        return results;
    }

    public async Task<SupplierResponse?> AddSupplierAsync(SupplierRequest request)
    {
        var supplier = new Supplier
        {
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email
        };

        context.Suppliers.Add(supplier);
        if (!await TrySaveChangesAsync())
            return null;

        return new SupplierResponse(supplier);
    }

    public async Task<SupplierResponse?> UpdateSupplierAsync(int supplierId, SupplierRequest request)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == supplierId);
        if (supplier is null)
            return null;

        supplier.Name = request.Name;
        supplier.PhoneNumber = request.PhoneNumber;
        supplier.Email = request.Email;

        if (!await TrySaveChangesAsync())
            return null;

        return new SupplierResponse(supplier);
    }

    public async Task<bool> DeleteSupplierAsync(int supplierId)
    {
        var supplier = await context.Suppliers.FirstOrDefaultAsync(s => s.Id == supplierId);
        if (supplier is null)
            return false;

        context.Suppliers.Remove(supplier);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }


    public async Task<Customer?> GetCustomerByIdAsync(int customerId)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(s => s.Id == customerId);
        return customer;
    }

    public async Task<QueryResponse<Customer>> QueryCustomersAsync(QuerySpecification<Customer> spec)
    {
        var results = await QueryResponse<Customer>.CreateAsync(context.Customers, spec);
        return results;
    }

    public async Task<Customer?> AddCustomerAsync(CustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name,
            Address = request.Address,
            Phone = request.Phone
        };

        context.Customers.Add(customer);
        if (!await TrySaveChangesAsync())
            return null;

        return customer;
    }

    public async Task<Customer?> UpdateCustomerAsync(int customerId, CustomerRequest request)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(s => s.Id == customerId);
        if (customer is null)
            return null;

        customer.Name = request.Name;
        customer.Address = request.Address;
        customer.Phone = request.Phone;

        if (!await TrySaveChangesAsync())
            return null;

        return customer;
    }

    public async Task<bool> DeleteCustomerAsync(int customerId)
    {
        var customer = await context.Customers.FirstOrDefaultAsync(s => s.Id == customerId);
        if (customer is null)
            return false;

        context.Customers.Remove(customer);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }
}