namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<decimal?> GetTotalProductInventoryCountAsync(int productId);
    Task<PaginatedList<Product>> GetProductsPaginatedAsync(PagingRequest pageInfo);
    Task<Product?> AddProductAsync(ProductRequest request);
    Task<Product?> ModifyProductAsync(int productId, ProductRequest request);
    Task<bool> DeleteProductAsync(int productId);

    // NOTE: Actually implement query
    Task<PaginatedList<FinishedGoodsInventory>> GetInventoryPaginatedAsync(PagingRequest pageInfo);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, GoodsInventoryRequest request);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);
}