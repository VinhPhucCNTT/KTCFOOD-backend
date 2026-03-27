namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IProductionService
{
    Task<PaginatedList<ProductionPlan>> GetPlansPaginatedAsync(PagingRequest pageInfo);
    Task<ProductionPlan?> QueryPlanByIdAsync(int planId);
    Task<ProductionPlan> CreateProductionPlanAsync(ProductionPlanRequest request);
    Task<ProductionPlan?> UpdateProductionPlanAsync(int planId, ProductionPlanRequest request);
    Task<bool> DeleteProductionPlanAsync(int planId);

    Task<PaginatedList<ProductionBatch>> GetBatchesPaginatedAsync(PagingRequest pageInfo);
    // TODO: Replace with proper query function
    Task<ProductionBatch?> QueryBatchByIdAsync(int batchId);
    Task<ProductionBatch?> CreateProductionBatchAsync(int planId); // Sets status to Planned
    Task<ProductionBatch?> UpdateProductionBatchAsync(int batchId, ProductionBatchRequest request); // Fail if NOT in planned
    Task<ProductionBatch?> StartProductionBatchAsync(int batchId); // Sets status to InProgress
    Task<ProductionBatch?> CancelProductionBatchAsync(int batchId, string? cancelReason); // Sets status to Canceled
    Task<ProductionBatch?> CompleteProductionBatchAsync(int batchId, int? actualQuantity); // Sets status to Completed
    Task<bool> DeleteProductionBatchAsync(int batchId);

    Task<PaginatedList<BOM>?> GetBOMsAsync(int productId, PagingRequest pageInfo);
    Task<List<BOM>?> UpdateBOMsAsync(int productId, List<BOMRequest> request);
    Task<List<MaterialImportRequest>> CreateImports(int productId, int batchId);

    Task<PaginatedList<ProductionLabor>?> GetLaborsAsync(int batchId, PagingRequest pageInfo);
    Task<List<ProductionLabor>?> UpdateLaborsAsync(int batchId, List<LaborRequest> request);
}