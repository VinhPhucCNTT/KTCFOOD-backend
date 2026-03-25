namespace Backend.Services;

using Backend.Entities;
using Backend.Models;

public interface IProductionService
{
    Task<PaginatedList<ProductionPlan>> GetPlansPaginatedAsync(int pageIndex, int pageSize);
    Task<ProductionPlan?> QueryPlanByIdAsync(int planId);
    Task<ProductionPlan> CreateProductionPlanAsync(ProductionPlanDto request);
    Task<ProductionPlan?> UpdateProductionPlanAsync(int planId, ProductionPlanDto request);
    Task<ProductionPlan?> ExecuteProductionPlanAsync(int planId);
    Task<ProductionPlan?> CancelProductionPlanAsync(int planId);
    Task<ProductionBatch?> CompleteProductionPlanAsync(int planId, int? actualQuantity);
    Task<bool> DeleteProductionPlanAsync(int planId);

    Task<PaginatedList<ProductionBatch>> GetBatchesPaginatedAsync(int pageIndex, int pageSize);
    Task<ProductionBatch?> QueryBatchByIdAsync(int batchId);
    Task<ProductionBatch?> UpdateProductionBatchAsync(int batchId, ProductionBatchDto request);
    Task<bool> DeleteProductionBatchAsync(int batchId);

    Task<List<BOM>?> GetBOMsAsync(int productId);
    // Removes all BOMs belong to a productId, then adds back the BOMs from request
    Task<List<BOM>?> UpdateBOMsAsync(int productId, List<BOMDto> request);

    Task<List<ProductionLabor>?> GetLaborsAsync(int batchId);
    Task<List<ProductionLabor>?> UpdateLaborsAsync(int batchId, List<LaborDto> request);
}