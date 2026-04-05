namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Entities;
using Backend.Data;

[Authorize(Roles = "Sales")]
[Route("api/sales")]
[ApiController]
public class SalesController(ISalesService salesService, AppDbContext dbContext) : ControllerBase
{
    private readonly ISalesService _salesService = salesService;

    [HttpGet("order/{orderId:int}")]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        var order = await _salesService.GetSalesOrderByIdAsync(orderId);
        if (order is null)
            return BadRequest("Sales order does not exist.");
        return Ok(order);
    }

    [AllowAnonymous]
    [HttpGet("order")]
    public async Task<ActionResult<QueryResponse<SalesOrderResponse>>> QuerySalesOrders(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        int? customerId = null,
        string? status = null,
        DateOnly? orderDate = null,
        DateOnly? orderDateMin = null,
        DateOnly? orderDateMax = null,
        DateOnly? deliveryDate = null,
        DateOnly? deliveryDateMin = null,
        DateOnly? deliveryDateMax = null)
    {
        List<string> sortable =
            ["Id", "CustomerId", "OrderDate", "DeliveryDate", "Status"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            return BadRequest($"Sort by column does not exist ({sortable}).");

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<SalesOrder>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (customerId is not null)
            spec.Filters.Add(o => o.CustomerId == customerId);

        if (!string.IsNullOrEmpty(status))
            spec.Filters.Add(o => o.Status.Contains(status, stringComparison));

        if (orderDate is not null)
            spec.Filters.Add(o => o.OrderDate == orderDate);
        else
        {
            if (orderDateMin is not null)
                spec.Filters.Add(o => o.OrderDate >= orderDateMin);
            if (orderDateMax is not null)
                spec.Filters.Add(o => o.OrderDate <= orderDateMax);
        }

        if (deliveryDate is not null)
            spec.Filters.Add(o => o.DeliveryDate == deliveryDate);
        else
        {
            if (deliveryDateMin is not null)
                spec.Filters.Add(o => o.DeliveryDate >= deliveryDateMin);
            if (deliveryDateMax is not null)
                spec.Filters.Add(o => o.DeliveryDate <= deliveryDateMax);
        }

        var results = await _salesService.QuerySalesOrdersAsync(spec);
        return Ok(results);
    }

    [HttpPut("order")]
    public async Task<IActionResult> CreateOrder(SalesOrderRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var order = await _salesService.CreateOrderAsync(request);
        if (order is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create order (Internal error).");
        }
        await transaction.CommitAsync();
        return Ok(order);
    }

    [HttpPost("order/{orderId:int}")]
    public async Task<IActionResult> UpdateOrder(int orderId, SalesOrderRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newOrder = await _salesService.UpdateSaleOrderAsync(orderId, request);
        if (newOrder is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot update sales order.");
        }

        await transaction.CommitAsync();
        return Ok(newOrder);
    }

    [HttpDelete("order/{orderId:int}")]
    public async Task<IActionResult> DeleteOrder(int orderId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _salesService.DeleteSaleOrderAsync(orderId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot delete sales order.");
        }

        await transaction.CommitAsync();
        return Ok();
    }


    [HttpGet("details/{detailId:int}")]
    public async Task<IActionResult> GetDetailById(int detailId)
    {
        var detail = await _salesService.GetOrderDetailByIdAsync(detailId);
        if (detail is null)
            return BadRequest("Order detail does not exist.");
        return Ok(detail);
    }

    [HttpGet("details/order/{orderId:int}")]
    public async Task<ActionResult<QueryResponse<OrderDetailResponse>>> GetDetailsByOrder(int orderId, [FromQuery] PagingRequest spec)
    {
        var details = await _salesService.GetOrderDetailsByOrderAsync(orderId, spec);
        if (details is null)
            return BadRequest("Sales order does not exist.");
        return Ok(details);
    }

    [HttpPut("details/{orderId:int}")]
    public async Task<IActionResult> AddOrUpdateOrderDetails(int orderId, List<OrderDetailRequest> request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var results = await _salesService.AddOrUpdateOrderDetailsAsync(orderId, request);
        if (results is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot update sales order details.");
        }

        await transaction.CommitAsync();
        return Ok(results);
    }


    [HttpGet("exports/{exportId:int}")]
    public async Task<IActionResult> GetFinishedGoodsExportById(int exportId)
    {
        var export = await _salesService.GetFinishedGoodsExportByIdAsync(exportId);
        if (export is null)
            return BadRequest("Export does not exist.");
        return Ok(export);
    }

    [AllowAnonymous]
    [HttpGet("exports")]
    public async Task<ActionResult<QueryResponse<FinishedGoodsExportResponse>>> QueryFinishedGoodsExports(
        int pageIndex = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? sortOrder = null,
        int? salesOrderId = null,
        int? productId = null,
        int? quantity = null,
        int? quantityMin = null,
        int? quantityMax = null,
        DateOnly? exportDate = null,
        DateOnly? exportDateMin = null,
        DateOnly? exportDateMax = null)
    {
        List<string> sortable =
            ["Id", "SalesOrderId", "ProductId", "Quantity", "ExportDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            return BadRequest($"Sort by column does not exist ({sortable}).");

        var spec = new QuerySpecification<FinishedGoodsExport>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (salesOrderId is not null)
            spec.Filters.Add(e => e.SalesOrderId == salesOrderId);

        if (productId is not null)
            spec.Filters.Add(e => e.ProductId == productId);

        if (quantity is not null)
            spec.Filters.Add(o => o.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(o => o.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(o => o.Quantity <= quantityMax);
        }

        if (exportDate is not null)
            spec.Filters.Add(o => o.ExportDate == exportDate);
        else
        {
            if (exportDateMin is not null)
                spec.Filters.Add(o => o.ExportDate >= exportDateMin);
            if (exportDateMax is not null)
                spec.Filters.Add(o => o.ExportDate <= exportDateMax);
        }

        var results = await _salesService.QueryFinishedGoodsExportsAsync(spec);
        return Ok(results);
    }

    [HttpPut("exports")]
    public async Task<IActionResult> CreateGoodsExport(FinishedGoodsExportRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var export = await _salesService.CreateGoodsExportAsync(request);
        if (export is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create goods export.");
        }

        await transaction.CommitAsync();
        return Ok(export);
    }

    [HttpDelete("exports/{exportId:int}")]
    public async Task<IActionResult> DeleteGoodsExport(int exportId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _salesService.DeleteGoodsExportAsync(exportId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot delete goods export.");
        }

        await transaction.CommitAsync();
        return Ok(result);
    }


    [HttpGet("suppliers/{supplierId:int}")]
    public async Task<IActionResult> GetSupplierById(int supplierId)
    {
        var supplier = await _salesService.GetSupplierByIdAsync(supplierId);
        if (supplier is null)
            return BadRequest("Supplier does not exist.");
        return Ok(supplier);
    }

    [AllowAnonymous]
    [HttpGet("suppliers")]
    public async Task<ActionResult<QueryResponse<SupplierResponse>>> QuerySuppliers(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        string? name = null,
        string? phoneNumber = null,
        string? email = null)
    {
        List<string> sortable =
            ["Id", "Name", "PhoneNumber", "Email"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            return BadRequest($"Sort by column does not exist ({sortable}).");

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<Supplier>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (!string.IsNullOrEmpty(name))
            spec.Filters.Add(s => s.Name.Contains(name, stringComparison));

        if (!string.IsNullOrEmpty(phoneNumber))
            spec.Filters.Add(s => s.PhoneNumber != null && s.PhoneNumber.Contains(phoneNumber, stringComparison));

        if (!string.IsNullOrEmpty(email))
            spec.Filters.Add(s => s.Email != null && s.Email.Contains(email, stringComparison));

        var results = await _salesService.QuerySuppliersAsync(spec);
        return Ok(results);
    }

    [HttpPut("suppliers")]
    public async Task<IActionResult> AddSupplier(SupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest("One or more model validation errors occured (PhoneNumber, Email).");

        var transaction = await dbContext.Database.BeginTransactionAsync();
        var supplier = await _salesService.AddSupplierAsync(request);
        if (supplier is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot add supplier (Internal error).");
        }

        await transaction.CommitAsync();
        return Ok(supplier);
    }

    [HttpPost("suppliers/{supplierId:int}")]
    public async Task<IActionResult> UpdateSupplier(int supplierId, SupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest("One or more model validation errors occured (PhoneNumber, Email).");

        var transaction = await dbContext.Database.BeginTransactionAsync();
        var supplier = await _salesService.UpdateSupplierAsync(supplierId, request);
        if (supplier is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot update supplier.");
        }

        await transaction.CommitAsync();
        return Ok(supplier);
    }

    [HttpDelete("suppliers/{supplierId:int}")]
    public async Task<IActionResult> DeleteSupplier(int supplierId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _salesService.DeleteSupplierAsync(supplierId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot delete supplier.");
        }

        await transaction.CommitAsync();
        return Ok();
    }

    [HttpGet("customers/{customerId:int}")]
    public async Task<IActionResult> GetCustomerById(int customerId)
    {
        var customer = await _salesService.GetCustomerByIdAsync(customerId);
        if (customer is null)
            return BadRequest("Customer does not exist.");
        return Ok(customer);
    }

    [AllowAnonymous]
    [HttpGet("customers")]
    public async Task<ActionResult<QueryResponse<Customer>>> QueryCustomers(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        string? name = null,
        string? phoneNumber = null,
        string? address = null)
    {
        List<string> sortable =
            ["Id", "Name", "PhoneNumber", "Email"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            return BadRequest($"Sort by column does not exist ({sortable}).");

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<Customer>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (!string.IsNullOrEmpty(name))
            spec.Filters.Add(s => s.Name.Contains(name, stringComparison));

        if (!string.IsNullOrEmpty(phoneNumber))
            spec.Filters.Add(s => s.Phone.Contains(phoneNumber, stringComparison));

        if (!string.IsNullOrEmpty(address))
            spec.Filters.Add(s => s.Address.Contains(address, stringComparison));

        var results = await _salesService.QueryCustomersAsync(spec);
        return Ok(results);
    }

    [HttpPut("customers")]
    public async Task<IActionResult> AddCustomer(CustomerRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid phone number format.");

        var transaction = await dbContext.Database.BeginTransactionAsync();
        var customer = await _salesService.AddCustomerAsync(request);
        if (customer is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot add customer (Internal error).");
        }

        await transaction.CommitAsync();
        return Ok(customer);
    }

    [HttpPost("customers/{customerId:int}")]
    public async Task<IActionResult> UpdateCustomer(int customerId, CustomerRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest("Invalid phone number format.");

        var transaction = await dbContext.Database.BeginTransactionAsync();
        var customer = await _salesService.UpdateCustomerAsync(customerId, request);
        if (customer is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot update customer.");
        }

        await transaction.CommitAsync();
        return Ok(customer);
    }

    [HttpDelete("customers/{customerId:int}")]
    public async Task<IActionResult> DeleteCustomer(int customerId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _salesService.DeleteCustomerAsync(customerId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot delete customer.");
        }

        await transaction.CommitAsync();
        return Ok();
    }
}