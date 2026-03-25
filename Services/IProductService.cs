namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IProductService
{
    Task<Product?> AddProductAsync(ProductDto request);
    Task<PaginatedList<Product>> GetProductsPaginated(int pageIndex, int pageSize, string? sortColumn);
    Task<Product?> ModifyProductAsync(int productId, ProductDto request);
    Task<bool> DeleteProductAsync(int productId);
    Task<List<Product>> QueryProductsByName(string productName);
    Task<Product?> QueryProductByCode(string productCode);
    Task<List<Product>> QueryProductsByUnit(string unit);
}