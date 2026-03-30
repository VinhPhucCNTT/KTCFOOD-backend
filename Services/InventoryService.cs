namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class InventoryService(AppDbContext context) : IInventoryService
{
    // PRODUCTS

    public async Task<int?> GetTotalProductInventoryCountAsync(int productId)
    {
        var inventory = context.FinishedGoodsInventories.Where(i => i.ProductId == productId);
        if (!await inventory.AnyAsync())
            return null;

        int result = 0;
        await inventory.ForEachAsync(i => result += i.Quantity);

        return result;
    }

    public async Task<PaginatedList<Product>> GetProductsPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<Product>.CreateAsync(context.Products, pageInfo);
        return list;
    }

    public async Task<QueryResponse<ProductResponse>> QueryProductsAsync(QuerySpecification<Product> spec)
    {
        var response = await QueryResponse<Product>.CreateAsync(context.Products, spec, p => new ProductResponse(p));
        return response;
    }

    public async Task<Product?> CreateProductAsync(ProductRequest request)
    {
        if (await context.Products.AnyAsync(p => p.ProductCode == request.ProductCode))
            return null;

        var product = new Product
        {
            ProductName = request.ProductName,
            ProductCode = request.ProductCode,
            Unit = request.Unit,
            StandardPrice = request.StandardPrice,
            CreatedAt = DateTime.Now
        };

        context.Products.Add(product);
        await context.SaveChangesAsync();

        return product;
    }

    public async Task<Product?> ModifyProductAsync(int productId, ProductRequest request)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (product is null)
            return null;

        product.ProductCode = request.ProductCode;
        product.ProductName = request.ProductName;
        product.Unit = request.Unit;
        product.StandardPrice = request.StandardPrice;

        await context.SaveChangesAsync();

        return product;
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var user = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (user is null)
            return false;

        context.Products.Remove(user);
        await context.SaveChangesAsync();

        return true;
    }


    // FINISHED GOODS INVENTORIES (note: this name sucks ass)

    public async Task<PaginatedList<FinishedGoodsInventory>> GetInventoryPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<FinishedGoodsInventory>.CreateAsync(context.FinishedGoodsInventories, pageInfo);
        return list;
    }

    public async Task<QueryResponse<FinishedGoodsInventory>> QueryInventoriesAsync(QuerySpecification<FinishedGoodsInventory> spec)
    {
        var response = await QueryResponse<FinishedGoodsInventory>.CreateAsync(context.FinishedGoodsInventories, spec);
        return response;
    }

    public async Task<FinishedGoodsInventory?> CreateGoodsInventory(GoodsInventoryCreateRequest request)
    {
        if (!await context.Products.AnyAsync(p => p.Id == request.ProductId) ||
            !await context.ProductionBatches.AnyAsync(b => b.Id == request.ProductionBatchId))
            return null;

        var goodInventory = new FinishedGoodsInventory
        {
            ProductId = request.ProductId,
            ProductionBatchId = request.ProductionBatchId,
            Quantity = request.Quantity,
            ProductionDate = request.ProductionDate,
            PreservationEndDate = request.PreservationEndDate
        };

        context.FinishedGoodsInventories.Add(goodInventory);
        await context.SaveChangesAsync();

        return goodInventory;
    }

    public async Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, DateOnly preservationEndDate)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        if (inventory is null)
            return null;

        inventory.PreservationEndDate = preservationEndDate;
        await context.SaveChangesAsync();

        return inventory;
    }

    public async Task<bool> DeleteGoodsInventoryAsync(int inventoryId)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        if (inventory is null)
            return false;

        context.FinishedGoodsInventories.Remove(inventory);
        await context.SaveChangesAsync();

        return true;
    }
}