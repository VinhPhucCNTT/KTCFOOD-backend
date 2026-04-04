namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class InventoryService(AppDbContext context) : IInventoryService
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

    // PRODUCTS

    public async Task<ProductResponse?> GetProductByIdAsync(int productId)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        return product is null ? null : new ProductResponse(product);
    }

    public async Task<int?> GetTotalProductInventoryCountAsync(int productId)
    {
        if (!await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var available = await context.FinishedGoodsInventories.Where(i => i.ProductId == productId).SumAsync(i => i.Quantity);
        var exported = await context.FinishedGoodsExports.Where(e => e.ProductId == productId).SumAsync(e => e.Quantity);

        return available - exported;
    }

    public async Task<QueryResponse<ProductResponse>> QueryProductsAsync(QuerySpecification<Product> spec)
    {
        var response = await QueryResponse<Product>.CreateAsync(context.Products, spec, p => new ProductResponse(p));
        return response;
    }

    public async Task<ProductResponse?> CreateProductAsync(ProductRequest request)
    {
        if (context.Products.Any(p => p.ProductCode == request.ProductCode))
            return null;
        if (request.StandardPrice < 0)
            return null;

        var product = new Product
        {
            ProductName = request.ProductName,
            ProductCode = request.ProductCode,
            Unit = request.Unit,
            StandardPrice = request.StandardPrice,
            PreservationDurationInDays = request.PreservationDurationInDays,
            CreatedAt = DateTime.Now
        };

        context.Products.Add(product);
        if (!await TrySaveChangesAsync())
            return null;

        return new ProductResponse(product);
    }

    public async Task<ProductResponse?> ModifyProductAsync(int productId, ProductRequest request)
    {
        var product = context.Products.FirstOrDefault(p => p.Id == productId);
        if (product is null)
            return null;

        product.ProductCode = request.ProductCode;
        product.ProductName = request.ProductName;
        product.Unit = request.Unit;
        product.StandardPrice = request.StandardPrice;
        product.PreservationDurationInDays = request.PreservationDurationInDays;

        if (!await TrySaveChangesAsync())
            return null;

        return new ProductResponse(product);
    }

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var user = context.Products.FirstOrDefault(p => p.Id == productId);
        if (user is null)
            return false;

        context.Products.Remove(user);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }


    // FINISHED GOODS INVENTORIES (note: this name sucks ass)

    public async Task<FinishedGoodsInventoryResponse?> GetInventoryByIdAsync(int inventoryId)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        return inventory is null ? null : new FinishedGoodsInventoryResponse(inventory);
    }

    public async Task<QueryResponse<FinishedGoodsInventoryResponse>> QueryInventoriesAsync(QuerySpecification<FinishedGoodsInventory> spec)
    {
        var response = await QueryResponse<FinishedGoodsInventoryResponse>.CreateAsync(context.FinishedGoodsInventories, spec, i => new FinishedGoodsInventoryResponse(i));
        return response;
    }

    public async Task<FinishedGoodsInventoryResponse?> CreateGoodsInventory(GoodsInventoryRequest request)
    {
        if (!await context.Products.AnyAsync(p => p.Id == request.ProductId) ||
            !await context.ProductionBatches.AnyAsync(b => b.Id == request.ProductionBatchId))
            return null;

        if (request.PreservationEndDate < DateOnly.FromDateTime(DateTime.Now))
            return null;
        if (request.Quantity < 0)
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
        if (!await TrySaveChangesAsync())
            return null;

        return new FinishedGoodsInventoryResponse(goodInventory);
    }

    public async Task<FinishedGoodsInventoryResponse?> ModifyGoodsInventoryAsync(int inventoryId, DateOnly preservationEndDate)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        if (inventory is null)
            return null;

        inventory.PreservationEndDate = preservationEndDate;
        if (!await TrySaveChangesAsync())
            return null;

        return new FinishedGoodsInventoryResponse(inventory);
    }

    public async Task<bool> DeleteGoodsInventoryAsync(int inventoryId)
    {
        var inventory = await context.FinishedGoodsInventories.FirstOrDefaultAsync(i => i.Id == inventoryId);
        if (inventory is null)
            return false;

        context.FinishedGoodsInventories.Remove(inventory);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }
}