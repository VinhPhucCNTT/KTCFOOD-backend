namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<Product?> GetProductByIdAsync(int productId);
    Task<int?> GetTotalProductInventoryCountAsync(int productId);
    Task<QueryResponse<ProductResponse>> QueryProductsAsync(QuerySpecification<Product> spec);
    Task<Product?> CreateProductAsync(ProductRequest request);
    Task<Product?> ModifyProductAsync(int productId, ProductRequest request);
    Task<bool> DeleteProductAsync(int productId);

    // NOTE: Actually implement query
    Task<QueryResponse<FinishedGoodsInventory>> QueryInventoriesAsync(QuerySpecification<FinishedGoodsInventory> spec);
    Task<FinishedGoodsInventory?> CreateGoodsInventory(GoodsInventoryCreateRequest request);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, DateOnly preservationEndDate);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);
}