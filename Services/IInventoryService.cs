namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<PaginatedList<FinishedGoodsInventory>> GetInventoryPaginatedAsync(PagingRequest pageInfo);
    Task<int?> GetProductInventoryCountAsync(int productId);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, InventoryRequest request);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);

    Task<Product?> AddProductAsync(ProductRequest request);
    Task<PaginatedList<Product>> GetProductsPaginated(int pageIndex, int pageSize, string? sortColumn);
    Task<Product?> ModifyProductAsync(int productId, ProductRequest request);
    Task<bool> DeleteProductAsync(int productId);
    Task<List<Product>> QueryProductsByName(string productName);
    Task<Product?> QueryProductByCode(string productCode);
    Task<List<Product>> QueryProductsByUnit(string unit);
}