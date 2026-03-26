namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class InventoryService(AppDbContext context) : IInventoryService
{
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

    public async Task<bool> DeleteProductAsync(int productId)
    {
        var user = await context.Products.FirstOrDefaultAsync(p => p.Id == productId);
        if (user is null)
            return false;

        context.Products.Remove(user);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<PaginatedList<Product>> GetProductsPaginated(int pageIndex, int pageSize, string? sortColumn)
    {
        // TODO: Implement sortColumn

        var list = await PaginatedList<Product>.CreateAsync(context.Products, pageIndex, pageSize);
        return list;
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

    public async Task<Product?> QueryProductByCode(string productCode)
    {
        var product = await context.Products.FirstOrDefaultAsync(p => p.ProductCode == productCode);
        return product;
    }

    public async Task<List<Product>> QueryProductsByName(string productName)
    {
        var products = context.Products.Where(p => p.ProductName == productName);
        return await products.ToListAsync();
    }

    public async Task<List<Product>> QueryProductsByUnit(string unit)
    {
        var products = context.Products.Where(p => p.Unit == unit);
        return await products.ToListAsync();
    }
}