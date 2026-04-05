namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Backend.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Data;

[Authorize(Roles = "Inventory")]
[Route("api/inventory")]
[ApiController]
public class InventoryController(IInventoryService inventoryService, AppDbContext dbContext) : ControllerBase
{
    private readonly IInventoryService _inventoryService = inventoryService;

    [HttpGet("product/{productId:int}/count")]
    public async Task<IActionResult> GetTotalInventoryCount(int productId)
    {
        var count = await _inventoryService.GetTotalProductInventoryCountAsync(productId);
        if (count is null)
            return BadRequest("Product does not exist in inventory.");
        return Ok(count);
    }

    [HttpGet("product/{productId:int}")]
    public async Task<IActionResult> GetProductById(int productId)
    {
        var product = await _inventoryService.GetProductByIdAsync(productId);
        if (product is null)
            return BadRequest("Product does not exist.");
        return Ok(product);
    }

    [AllowAnonymous]
    [HttpGet("product")]
    public async Task<ActionResult<QueryResponse<ProductResponse>>> QueryProducts(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        string? productCode = null,
        string? productName = null,
        string? unit = null,
        decimal? standardPrice = null,
        decimal? standardPriceMin = null,
        decimal? standardPriceMax = null,
        DateTime? createdAt = null,
        DateTime? createdAtMin = null,
        DateTime? createdAtMax = null)
    {
        List<string> sortable =
            ["Id", "ProductCode", "ProductName", "Unit", "StandardPrice", "CreatedAt"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<Product>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (!string.IsNullOrEmpty(productCode))
            spec.Filters.Add(p => p.ProductCode.Contains(productCode, stringComparison));

        if (!string.IsNullOrEmpty(productName))
            spec.Filters.Add(p => p.ProductName.Contains(productName, stringComparison));

        if (!string.IsNullOrEmpty(unit))
            spec.Filters.Add(p => p.Unit.Contains(unit, stringComparison));

        if (standardPrice is not null)
            spec.Filters.Add(p => p.StandardPrice == standardPrice);
        else
        {
            if (standardPriceMin is not null)
                spec.Filters.Add(p => p.StandardPrice >= standardPriceMin);
            if (standardPriceMax is not null)
                spec.Filters.Add(p => p.StandardPrice <= standardPriceMax);
        }

        if (createdAt is not null)
            spec.Filters.Add(p => p.CreatedAt == createdAt);
        else
        {
            if (createdAtMin is not null)
                spec.Filters.Add(p => p.CreatedAt >= createdAtMin);
            if (createdAtMax is not null)
                spec.Filters.Add(p => p.CreatedAt <= createdAtMax);
        }

        var results = await _inventoryService.QueryProductsAsync(spec);
        return Ok(results);
    }

    [HttpPut("product")]
    public async Task<IActionResult> AddProduct(ProductRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var product = await _inventoryService.CreateProductAsync(request);
        if (product is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create product.");
        }

        await transaction.CommitAsync();
        return Ok(product);
    }

    [HttpPost("product/{productId:int}")]
    public async Task<IActionResult> ModifyProduct(int productId, ProductRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newProduct = await _inventoryService.ModifyProductAsync(productId, request);
        if (newProduct is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Product does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(newProduct);
    }

    [HttpDelete("product/{productId:int}")]
    public async Task<IActionResult> DeleteProduct(int productId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _inventoryService.DeleteProductAsync(productId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Product does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }

    [HttpGet("{inventoryId:int}")]
    public async Task<IActionResult> GetInventoryById(int inventoryId)
    {
        var inventory = await _inventoryService.GetInventoryByIdAsync(inventoryId);
        if (inventory is null)
            return BadRequest("Inventory does not exist");
        return Ok(inventory);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<QueryResponse<FinishedGoodsInventoryResponse>>> QueryInventories(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        int? productId = null,
        int? productionBatchId = null,
        int? quantity = null,
        int? quantityMin = null,
        int? quantityMax = null,
        DateOnly? productionDate = null,
        DateOnly? productionDateMin = null,
        DateOnly? productionDateMax = null,
        DateOnly? preservationEndDate = null,
        DateOnly? preservationEndDateMin = null,
        DateOnly? preservationEndDateMax = null)
    {
        List<string> sortable =
            ["Id", "ProductId", "ProductionBatchId", "Quantity", "ProductionDate", "PreservationEndDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<FinishedGoodsInventory>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (productId is not null)
            spec.Filters.Add(i => i.ProductId == productId);

        if (productionBatchId is not null)
            spec.Filters.Add(i => i.ProductionBatchId == productionBatchId);

        if (quantity is not null)
            spec.Filters.Add(i => i.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(i => i.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(i => i.Quantity <= quantityMax);
        }

        if (productionDate is not null)
            spec.Filters.Add(i => i.ProductionDate == productionDate);
        else
        {
            if (productionDateMin is not null)
                spec.Filters.Add(i => i.ProductionDate >= productionDateMin);
            if (productionDateMax is not null)
                spec.Filters.Add(i => i.ProductionDate <= productionDateMax);
        }

        if (preservationEndDate is not null)
            spec.Filters.Add(i => i.PreservationEndDate == preservationEndDate);
        else
        {
            if (preservationEndDateMin is not null)
                spec.Filters.Add(i => i.PreservationEndDate >= preservationEndDateMin);
            if (preservationEndDateMax is not null)
                spec.Filters.Add(i => i.PreservationEndDate <= preservationEndDateMax);
        }

        var results = await _inventoryService.QueryInventoriesAsync(spec);
        return Ok(results);
    }

    [HttpPost("{inventoryId:int}")]
    public async Task<IActionResult> UpdateInventory(int inventoryId, DateOnly preservationEndDate)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newInventory = await _inventoryService.ModifyGoodsInventoryAsync(inventoryId, preservationEndDate);
        if (newInventory is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Inventory item does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(newInventory);
    }

    [HttpDelete("{inventoryId:int})")]
    public async Task<IActionResult> DeleteInventory(int inventoryId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _inventoryService.DeleteGoodsInventoryAsync(inventoryId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Inventory item does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }
}