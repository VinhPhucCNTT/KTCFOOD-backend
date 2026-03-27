namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class InventoryService(AppDbContext context) : IInventoryService
{
    // PRODUCTS

    public async Task<decimal?> GetTotalProductInventoryCountAsync(int productId)
    {
        var inventory = context.FinishedGoodsInventories.Where(i => i.ProductId == productId);
        if (!await inventory.AnyAsync())
            return null;

        decimal result = 0;
        await inventory.ForEachAsync(i => result += i.Quantity);

        return result;
    }

    public async Task<PaginatedList<Product>> GetProductsPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<Product>.CreateAsync(context.Products, pageInfo);
        return list;
    }

    public async Task<Product?> AddProductAsync(ProductRequest request)
    {
        if (await context.Products.AnyAsync(p => p.ProductCode == request.ProductCode))
            return null;

        var product = new Product
        {
            ProductName = request.ProductName,
            ProductCode = request.ProductCode,
            Unit = request.Unit,
            StandardPrice = request.StandardPrice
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

    public async Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, GoodsInventoryRequest request)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        if (inventory is null)
            return null;

        inventory.PreservationEndDate = request.PreservationEndDate;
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