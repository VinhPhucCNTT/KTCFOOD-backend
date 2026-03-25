namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<int?> GetProductInventoryCountAsync(int productId);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, FinishedGoodsInventoryDto request);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);

    Task<Product?> AddProductAsync(ProductDto request);
    Task<PaginatedList<Product>> GetProductsPaginated(int pageIndex, int pageSize, string? sortColumn);
    Task<Product?> ModifyProductAsync(int productId, ProductDto request);
    Task<bool> DeleteProductAsync(int productId);
    Task<List<Product>> QueryProductsByName(string productName);
    Task<Product?> QueryProductByCode(string productCode);
    Task<List<Product>> QueryProductsByUnit(string unit);
}