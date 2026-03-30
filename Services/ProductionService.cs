namespace Backend.Services;

using System.Net;
using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class ProductionService(AppDbContext context, IMaterialAndPackagingService materialAndPackagingService, IInventoryService inventoryService) : IProductionService
{
    // PRODUCTION PLAN

    public async Task<ProductionPlanResponse?> GetProductionPlanByIdAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        return plan is null ? null : new ProductionPlanResponse(plan);
    }

    public async Task<int?> GetPlansRemainingItemsAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null) return null;

        return await _getPlanRemainingItemsAsync(plan);
    }

    public async Task<bool> IsProductionPlanFinishedAsync(int planId)
    {
        // Is the plan valid?
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return false;
        if (plan.Status == ProductionPlanStatus.Finished)
            return true;

        // Is there enough in inventory?
        var inventoryCount = await inventoryService.GetTotalProductInventoryCountAsync(plan.ProductId);
        if (inventoryCount is null)
            return false;
        if (inventoryCount >= plan.PlannedQuantity)
            return true;

        // Are all of its associated batches marked as completed?
        int acc = 0;
        var batches = await GetProductionPlanBatchesAsync(planId);
        if (batches is null) return false; // NOTE: Shouldn't happen
        foreach (var batch in batches)
        {
            if (batch.Status != ProductionBatchStatus.Finished)
                return false;
            acc += batch.ActualQuantity;
        }

        // Does it all adds up to (and exceeding?) the planned quantity?
        return acc >= plan.PlannedQuantity;
    }

    public async Task<QueryResponse<ProductionPlanResponse>> QueryPlansAsync(QuerySpecification<ProductionPlan> spec)
    {
        var response = await QueryResponse<ProductionPlan>.CreateAsync(context.ProductionPlans, spec, p => new ProductionPlanResponse(p));
        return response;
    }

    public async Task<ProductionPlanResponse> CreateProductionPlanAsync(ProductionPlanRequest request)
    {
        var plan = new ProductionPlan
        {
            ProductId = request.ProductId,
            Status = ProductionPlanStatus.Drafted,
            PlannedQuantity = request.PlannedQuantity,
            Shift = request.Shift,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        };

        context.ProductionPlans.Add(plan);
        await context.SaveChangesAsync();

        return new ProductionPlanResponse(plan);
    }

    public async Task<ProductionPlanResponse?> UpdateProductionPlanAsync(int planId, ProductionPlanRequest request)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status != ProductionPlanStatus.Drafted)
            return null;

        plan.ProductId = request.ProductId; // NOTE: Frontend should recheck BOMs if productId change
        plan.PlannedQuantity = request.PlannedQuantity;
        plan.Shift = request.Shift;
        plan.StartDate = request.StartDate;
        plan.EndDate = request.EndDate;

        await context.SaveChangesAsync();

        return new ProductionPlanResponse(plan);
    }

    public async Task<bool> DeleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status != ProductionPlanStatus.Drafted)
            return false;

        context.ProductionPlans.Remove(plan);
        await context.SaveChangesAsync();

        return true;
    }

    // Marks a production plan as completed
    // Will be called once the last production batch is finished
    private async Task<bool> CompleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null) return false;
        if (plan.Status == ProductionPlanStatus.Finished) return true;

        var result = await IsProductionPlanFinishedAsync(planId);
        if (!result) return false;

        plan.Status = ProductionPlanStatus.Finished;
        await context.SaveChangesAsync();

        return true;
    }

    // PRODUCTION BATCH

    public async Task<ProductionBatchResponse?> GetProductionBatchByIdAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        return batch is null ? null : new ProductionBatchResponse(batch);
    }

    public async Task<List<ProductionBatchResponse>?> GetProductionPlanBatchesAsync(int planId)
    {
        var list = await context.ProductionBatches.Where(b => b.ProductionPlanId == planId).Select(b => new ProductionBatchResponse(b)).ToListAsync();
        return list;
    }

    public async Task<QueryResponse<ProductionBatchResponse>> QueryBatchesAsync(QuerySpecification<ProductionBatch> spec)
    {
        var response = await QueryResponse<ProductionBatchResponse>.CreateAsync(context.ProductionBatches, spec, b => new ProductionBatchResponse(b));
        return response;
    }

    public async Task<ProductionBatchResponse?> CreateProductionBatchAsync(int planId, int plannedQuantity)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status == ProductionPlanStatus.Finished)
            return null;

        var temp = await IsBOMSatisfiedAsync(planId);
        if (temp is null || temp == false)
            return null;

        if (plan.Status == ProductionPlanStatus.Drafted)
            plan.Status = ProductionPlanStatus.InProgress;

        int remaining = await _getPlanRemainingItemsAsync(plan);
        if (remaining <= 0) return null; // Plan is already full
        plannedQuantity = Math.Min(remaining, plannedQuantity);

        var batch = new ProductionBatch
        {
            Status = ProductionBatchStatus.Planned,
            ProductId = plan.ProductId,
            ProductionPlanId = plan.Id,
            ProductionDate = DateOnly.FromDateTime(DateTime.Now),
            Shift = plan.Shift,
            PlannedQuantity = plannedQuantity,
            ActualQuantity = 0,
        };

        context.ProductionBatches.Add(batch);
        plan.PlannedQuantity -= plannedQuantity;
        await context.SaveChangesAsync();

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> UpdateProductionBatchAsync(int batchId, ProductionBatchRequest request)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;
        if (batch.Status != ProductionBatchStatus.Planned)
            return null;

        batch.ProductionDate = request.ProductionDate;
        batch.Shift = request.Shift;
        batch.PlannedQuantity = request.PlannedQuantity;

        await context.SaveChangesAsync();

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> StartProductionBatchAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;
        if (batch.Status != ProductionBatchStatus.Planned)
            return null;

        var temp = await IsBOMSatisfiedAsync(batch.ProductionPlanId);
        if (temp is null || temp == false)
            return null;

        // Creates material exports (also subtracts BOM)
        var matExports = await materialAndPackagingService.CreateMaterialExportsAsync(batchId, batch.ProductId);
        if (matExports is null)
            return null;

        var packMatExports = await materialAndPackagingService.CreatePackagingExportsAsync(batchId, batch.ProductId);
        if (packMatExports is null)
        { // REVERT
            context.MaterialExports.RemoveRange(matExports);
            await context.SaveChangesAsync();
            return null;
        }

        batch.ProductionDate = DateOnly.FromDateTime(DateTime.Now);
        batch.Status = ProductionBatchStatus.InProgress;
        batch.ActualQuantity = 0; // Sanity check

        await context.SaveChangesAsync();

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> CancelProductionBatchAsync(int batchId, string? cancelReason)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;

        // Creates material imports (re-add BOM)
        var matImports = await materialAndPackagingService.CreateMaterialImportsAsync(await CreateMaterialImportRequests(batch.ProductId, batch.Id), MaterialImportReason.BatchCanceled, batch.Id);
        if (matImports is null)
            return null;

        var pacImports = await materialAndPackagingService.CreatePackagingImportsAsync(await CreatePackagaingImportRequests(batch.ProductId, batch.Id), PackagingImportReason.BatchCanceled, batch.Id);
        if (pacImports is null)
        { // REVERT
            context.MaterialImports.RemoveRange(matImports);
            await context.SaveChangesAsync();
            return null;
        }

        batch.Status = ProductionBatchStatus.Canceled;
        batch.CanceledAt = DateTime.Now;
        batch.CancelReason = cancelReason;
        await context.SaveChangesAsync();

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> CompleteProductionBatchAsync(int batchId, int? actualQuantity)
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

        // Attempts to complete the plan
        await CompleteProductionPlanAsync(batch.ProductionPlanId);

        return new ProductionBatchResponse(batch);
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

    private async Task<int> _getPlanRemainingItemsAsync(ProductionPlan productionPlan)
    {
        var batches = context.ProductionBatches.Where(b => b.ProductionPlanId == productionPlan.Id);
        int acc = 0;
        foreach (var batch in batches)
        {
            if (batch.Status != ProductionBatchStatus.Canceled)
                acc += batch.ActualQuantity;
        }

        return productionPlan.PlannedQuantity - acc;
    }

    // BOM

    public async Task<bool?> IsBOMSatisfiedAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null) return null;

        var boms = context.BOMs.Where(b => b.ProductId == plan.ProductId);
        if (!await boms.AnyAsync()) return null;

        foreach (var bom in boms)
        {
            decimal? materials;
            if (bom.IsMaterial)
            {
                if (bom.MaterialId is null) return null;
                materials = await materialAndPackagingService.GetMaterialAvailableQuantity(bom.MaterialId ?? -1);
            }
            else
            {
                if (bom.PackagingMaterialId is null) return null;
                materials = await materialAndPackagingService.GetPackagingMaterialAvailableQuantity(bom.PackagingMaterialId ?? -1);
            }
            if (materials is null) return false;

            var required = plan.PlannedQuantity * bom.QuantityPerUnit;
            if (required > materials) return false;
        }

        return true;
    }

    public async Task<QueryResponse<BOMResponse>?> QueryBOMsAsync(QuerySpecification<BOM> spec) // NOTE: Controller enforces productId filter
    {
        var response = await QueryResponse<BOMResponse>.CreateAsync(context.BOMs, spec, b => new BOMResponse(b));
        return response;
    }

    public async Task<List<BOMResponse>?> UpdateBOMsAsync(int productId, List<BOMRequest> requests)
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
                ProductId = productId,
                QuantityPerUnit = r.QuantityPerUnit,
            };

            if (r.IsMaterial)
            {
                bom.MaterialId = r.OriginId;
                bom.IsMaterial = true;
            }
            else
            {
                bom.PackagingMaterialId = r.OriginId;
                bom.IsMaterial = false;
            }

            boms.Add(bom);
        });

        context.BOMs.AddRange(boms);
        await context.SaveChangesAsync();

        var response = boms.Select(b => new BOMResponse(b)).ToList();

        return response;
    }

    public async Task<List<MaterialImportRequest>> CreateMaterialImportRequests(int productId, int batchId)
    {
        var importRequests = new List<MaterialImportRequest>();
        var boms = context.BOMs.Where(b => b.ProductId == productId);
        var dateNow = DateOnly.FromDateTime(DateTime.Now);

        await boms.ForEachAsync(b =>
        {
            if (!b.IsMaterial) return;
            var importRequest = new MaterialImportRequest
            {
                MaterialId = b.MaterialId ?? -1,
                Quantity = b.QuantityPerUnit,
                ImportCost = 0,
                ImportDate = dateNow,
                Status = $"Batch #{batchId} cancelation reimport.",
            };

            importRequests.Add(importRequest);
        });

        return importRequests;
    }

    public async Task<List<PackagingImportRequest>> CreatePackagaingImportRequests(int productId, int batchId)
    {
        var importRequests = new List<PackagingImportRequest>();
        var boms = context.BOMs.Where(b => b.ProductId == productId);
        var dateNow = DateOnly.FromDateTime(DateTime.Now);

        await boms.ForEachAsync(b =>
        {
            if (!b.IsMaterial) return;
            var importRequest = new PackagingImportRequest
            {
                PackagingMaterialId = b.PackagingMaterialId ?? -1,
                OriginId = b.Id,
                Quantity = Decimal.ToInt32(b.QuantityPerUnit),
                ImportDate = dateNow,
            };

            importRequests.Add(importRequest);
        });

        return importRequests;
    }

    // PRODUCTION LABOR

    public async Task<PaginatedList<ProductionLaborResponse>?> GetLaborsAsync(int batchId, PagingRequest pageInfo)
    {
        if (!await context.ProductionBatches.AnyAsync(b => b.Id == batchId))
            return null;

        var list = context.ProductionLabors.Where(l => l.ProductionBatchId == batchId);
        return await PaginatedList<ProductionLabor>.CreateAsync(list, pageInfo, l => new ProductionLaborResponse(l));
    }

    public async Task<List<ProductionLaborResponse>?> UpdateLaborsAsync(int batchId, List<LaborRequest> requests)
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

        var response = labors.Select(l => new ProductionLaborResponse(l)).ToList();

        return response;
    }
}