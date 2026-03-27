using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class ProductionService(AppDbContext context, IMaterialAndPackagingService materialAndPackagingService) : IProductionService
{
    // PRODUCTION PLAN

    public async Task<PaginatedList<ProductionPlan>> GetPlansPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<ProductionPlan>.CreateAsync(context.ProductionPlans, pageInfo);
        return list;
    }

    public async Task<ProductionPlan?> QueryPlanByIdAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        return plan;
    }

    public async Task<ProductionPlan> CreateProductionPlanAsync(ProductionPlanRequest request)
    {
        var plan = new ProductionPlan
        {
            ProductId = request.ProductId,
            PlannedQuantity = request.PlannedQuantity,
            Shift = request.Shift,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        };

        return plan;
    }

    public async Task<ProductionPlan?> UpdateProductionPlanAsync(int planId, ProductionPlanRequest request)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return null;

        plan.ProductId = request.ProductId; // NOTE: Frontend should recheck BOMs if productId change
        plan.PlannedQuantity = request.PlannedQuantity;
        plan.Shift = request.Shift;
        plan.StartDate = request.StartDate;
        plan.EndDate = request.EndDate;

        await context.SaveChangesAsync();

        return plan;
    }

    public async Task<bool> DeleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return false;

        // FRONTEND: Note that deleting a production plan will also delete all its batches.
        context.ProductionPlans.Remove(plan);
        await context.SaveChangesAsync();

        return true;
    }

    // PRODUCTION BATCH

    public async Task<PaginatedList<ProductionBatch>> GetBatchesPaginatedAsync(PagingRequest pageInfo)
    {
        var list = await PaginatedList<ProductionBatch>.CreateAsync(context.ProductionBatches, pageInfo);
        return list;
    }

    public async Task<ProductionBatch?> QueryBatchByIdAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        return batch;

    }

    public async Task<ProductionBatch?> CreateProductionBatchAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return null;

        var batch = new ProductionBatch
        {
            ProductId = plan.ProductId,
            ProductionDate = DateOnly.FromDateTime(DateTime.Now),
            Shift = plan.Shift,
            PlannedQuantity = plan.PlannedQuantity,
            ActualQuantity = .0M,
            Status = ProductionBatchStatus.Planned
        };

        context.ProductionBatches.Add(batch);
        await context.SaveChangesAsync();

        return batch;
    }


    public async Task<ProductionBatch?> UpdateProductionBatchAsync(int batchId, ProductionBatchRequest request)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;
        if (batch.Status != ProductionBatchStatus.Planned)
            return null;

        batch.ProductionDate = request.ProductionDate;
        batch.Shift = request.Shift;
        batch.PlannedQuantity = request.PlannedQuantity;

        return batch;
    }

    public async Task<ProductionBatch?> StartProductionBatchAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;
        if (batch.Status != ProductionBatchStatus.Planned)
            return null;

        // Creates material exports (also subtracts BOM)
        var matExports = await materialAndPackagingService.CreateMaterialExportsAsync(batchId, batch.ProductId);
        if (matExports is null)
            return null;

        batch.ProductionDate = DateOnly.FromDateTime(DateTime.Now);
        batch.Status = ProductionBatchStatus.InProgress;
        batch.ActualQuantity = 0; // Sanity check

        return batch;
    }

    public async Task<ProductionBatch?> CancelProductionBatchAsync(int batchId, string? cancelReason)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;

        // Creates material imports (re-add BOM)
        var matImports = await materialAndPackagingService.CreateMaterialImportsAsync(await CreateImports(batch.ProductId, batch.Id), MaterialImportReason.BatchCanceled, batch.Id);
        if (matImports is null)
            return null;

        batch.Status = ProductionBatchStatus.Canceled;
        batch.CanceledAt = DateTime.Now;
        batch.CancelReason = cancelReason;
        await context.SaveChangesAsync();

        return batch;
    }

    public async Task<ProductionBatch?> CompleteProductionBatchAsync(int batchId, int? actualQuantity)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;

        var materialExports = await materialAndPackagingService.CreateMaterialExportsAsync(batchId, batch.ProductId);
        if (materialExports is null)
        {
            return null;
        }

        batch.Status = ProductionBatchStatus.Finished;
        batch.ActualQuantity = actualQuantity ?? batch.PlannedQuantity;
        await context.SaveChangesAsync();

        return batch;
    }

    public async Task<bool> DeleteProductionBatchAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return false;
        if (batch.Status == ProductionBatchStatus.Planned || batch.Status == ProductionBatchStatus.Canceled)
            return false;

        context.ProductionBatches.Remove(batch);
        await context.SaveChangesAsync();

        return true;
    }

    // BOM

    public async Task<PaginatedList<BOM>?> GetBOMsAsync(int productId, PagingRequest pageInfo)
    {
        if (!await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var list = context.BOMs.Where(b => b.ProductId == productId);
        return await PaginatedList<BOM>.CreateAsync(list, pageInfo);
    }

    public async Task<List<BOM>?> UpdateBOMsAsync(int productId, List<BOMRequest> requests)
    {
        if (!await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var list = context.BOMs.Where(b => b.ProductId == productId);
        if (!await list.AnyAsync())
            return null;

        var boms = new List<BOM>();

        context.BOMs.RemoveRange(list);
        requests.ForEach(r =>
        {
            var bom = new BOM
            {
                MaterialId = r.MaterialId,
                ProductId = productId,
                QuantityPerUnit = r.QuantityPerUnit,
            };

            boms.Add(bom);
        });

        context.BOMs.AddRange(boms);
        await context.SaveChangesAsync();

        return boms;
    }

    private async Task<List<MaterialImportRequest>> CreateImports(int productId, int batchId)
    {
        var importRequests = new List<MaterialImportRequest>();
        var boms = context.BOMs.Where(b => b.ProductId == productId);
        var dateNow = DateOnly.FromDateTime(DateTime.Now);

        await boms.ForEachAsync(b =>
        {
            var importRequest = new MaterialImportRequest
            {
                MaterialId = b.MaterialId,
                OriginId = b.Id,
                Quantity = b.QuantityPerUnit,
                ImportCost = 0,
                ImportDate = dateNow,
                Status = $"Batch #{batchId} cancelation reimport.",
            };

            importRequests.Add(importRequest);
        });

        return importRequests;
    }

    // PRODUCTION LABOR

    public async Task<PaginatedList<ProductionLabor>?> GetLaborsAsync(int batchId, PagingRequest pageInfo)
    {
        if (!await context.ProductionBatches.AnyAsync(b => b.Id == batchId))
            return null;

        var list = context.ProductionLabors.Where(l => l.BatchId == batchId);
        return await PaginatedList<ProductionLabor>.CreateAsync(list, pageInfo);
    }

    public async Task<List<ProductionLabor>?> UpdateLaborsAsync(int batchId, List<LaborRequest> requests)
    {
        if (!await context.ProductionBatches.AnyAsync(b => b.Id == batchId))
            return null;

        var list = context.ProductionLabors.Where(l => l.Id == batchId);
        if (!await list.AnyAsync())
            return null;

        var labors = new List<ProductionLabor>();

        context.ProductionLabors.RemoveRange(list);
        requests.ForEach(r =>
        {
            var labor = new ProductionLabor
            {
                WorkerCount = r.WorkerCount,
                WorkDate = r.WorkDate,
                Note = r.Note
            };

            labors.Add(labor);
        });

        context.ProductionLabors.AddRange(labors);
        await context.SaveChangesAsync();

        return labors;
    }
}