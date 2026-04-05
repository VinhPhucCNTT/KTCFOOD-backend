namespace Backend.Services;

using System.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore.Storage;

public interface IProductionService
{
    Task<ProductionPlanResponse?> GetProductionPlanByIdAsync(int planId);
    Task<int?> GetPlanRemainingItemsAsync(int planId);
    Task<bool> IsProductionPlanFinishedAsync(int planId);
    Task<QueryResponse<ProductionPlanResponse>> QueryPlansAsync(QuerySpecification<ProductionPlan> spec);
    Task<ProductionPlanResponse?> CreateProductionPlanAsync(ProductionPlanRequest request);
    Task<ProductionPlanResponse?> UpdateProductionPlanAsync(int planId, ProductionPlanRequest request);
    Task<bool> DeleteProductionPlanAsync(int planId); // Can only delete when drafted
    Task<bool> CompleteProductionPlanAsync(int planId);

    Task<ProductionBatchResponse?> GetProductionBatchByIdAsync(int batchId);
    Task<List<ProductionBatchResponse>?> GetProductionPlanBatchesAsync(int planId);
    Task<QueryResponse<ProductionBatchResponse>> QueryBatchesAsync(QuerySpecification<ProductionBatch> spec);
    Task<ProductionBatchResponse?> CreateProductionBatchAsync(int planId, int plannedQuantity); // Sets status to Planned
    Task<ProductionBatchResponse?> UpdateProductionBatchAsync(int batchId, ProductionBatchRequest request); // Fail if NOT in planned
    Task<ProductionBatchResponse?> StartProductionBatchAsync(int batchId); // Sets status to InProgress
    Task<ProductionBatchResponse?> CancelProductionBatchAsync(int batchId, string? cancelReason); // Sets status to Canceled
    Task<ProductionBatchResponse?> CompleteProductionBatchAsync(int batchId, int? actualQuantity); // Sets status to Completed
    Task<bool> DeleteProductionBatchAsync(int batchId);

    Task<BOMResponse?> GetBOMByIdAsync(int bomId);
    Task<bool?> IsBOMSatisfiedAsync(int planId);
    Task<QueryResponse<BOMResponse>?> QueryBOMsAsync(QuerySpecification<BOM> spec);
    Task<List<BOMResponse>?> AddOrUpdateBOMsAsync(int productId, List<BOMRequest> request);
    Task<List<MaterialImportRequest>> CreateMaterialImportRequests(int productId, int batchId);
    Task<List<PackagingImportRequest>> CreatePackagaingImportRequests(int productId, int batchId);

    Task<QueryResponse<ProductionLaborResponse>?> GetLaborsAsync(int batchId, PagingRequest pageInfo);
    Task<List<ProductionLaborResponse>?> UpdateLaborsAsync(int batchId, List<LaborRequest> request);
}