namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<ProductResponse?> GetProductByIdAsync(int productId);
    Task<int?> GetTotalProductInventoryCountAsync(int productId);
    Task<QueryResponse<ProductResponse>> QueryProductsAsync(QuerySpecification<Product> spec);
    Task<ProductResponse?> CreateProductAsync(ProductRequest request);
    Task<ProductResponse?> ModifyProductAsync(int productId, ProductRequest request);
    Task<bool> DeleteProductAsync(int productId);

    // NOTE: Actually implement query
    Task<QueryResponse<FinishedGoodsInventoryResponse>> QueryInventoriesAsync(QuerySpecification<FinishedGoodsInventory> spec);
    Task<FinishedGoodsInventoryResponse?> CreateGoodsInventory(GoodsInventoryRequest request);
    Task<FinishedGoodsInventoryResponse?> ModifyGoodsInventoryAsync(int inventoryId, DateOnly preservationEndDate);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);
}