namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<int?> GetTotalProductInventoryCountAsync(int productId);
    Task<PaginatedList<Product>> GetProductsPaginatedAsync(PagingRequest pageInfo);
    Task<Product?> CreateProductAsync(ProductRequest request);
    Task<Product?> ModifyProductAsync(int productId, ProductRequest request);
    Task<bool> DeleteProductAsync(int productId);

    // NOTE: Actually implement query
    Task<PaginatedList<FinishedGoodsInventory>> GetInventoryPaginatedAsync(PagingRequest pageInfo);
    Task<FinishedGoodsInventory?> CreateGoodsInventory(GoodsInventoryCreateRequest request);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, DateOnly preservationEndDate);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);
}