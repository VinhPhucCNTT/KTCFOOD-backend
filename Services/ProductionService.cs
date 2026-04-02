namespace Backend.Services;

using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

public class ProductionService(AppDbContext context, IMaterialAndPackagingService materialAndPackagingService, IInventoryService inventoryService) : IProductionService
{
    private async Task<bool> TrySaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return false;
        }
        return true;
    }

    // [PRODUCTION PLAN]

    public async Task<ProductionPlanResponse?> GetProductionPlanByIdAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        return plan is null ? null : new ProductionPlanResponse(plan);
    }

    public async Task<int?> GetPlanRemainingItemsAsync(int planId)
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

        // Is there already enough in inventory?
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
            if (batch.Status == ProductionBatchStatus.Canceled) continue; // Does not count ones that are canceled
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

    public async Task<ProductionPlanResponse?> CreateProductionPlanAsync(ProductionPlanRequest request)
    {
        if (request.PlannedQuantity < 0) return null;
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
        if (!await TrySaveChangesAsync())
            return null;

        return new ProductionPlanResponse(plan);
    }

    public async Task<ProductionPlanResponse?> UpdateProductionPlanAsync(int planId, ProductionPlanRequest request)
    {
        if (request.PlannedQuantity < 0) return null;

        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status != ProductionPlanStatus.Drafted)
            return null;

        plan.ProductId = request.ProductId; // NOTE: Frontend should recheck BOMs if productId change
        plan.PlannedQuantity = request.PlannedQuantity;
        plan.Shift = request.Shift;
        plan.StartDate = request.StartDate;
        plan.EndDate = request.EndDate;

        if (!await TrySaveChangesAsync())
            return null;

        return new ProductionPlanResponse(plan);
    }

    public async Task<bool> DeleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status != ProductionPlanStatus.Drafted)
            return false;

        context.ProductionPlans.Remove(plan);
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    // Marks a production plan as completed
    // Will be called once the last production batch is finished
    public async Task<bool> CompleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null) return false;
        if (plan.Status == ProductionPlanStatus.Finished) return true;

        var result = await IsProductionPlanFinishedAsync(planId);
        if (!result) return false;

        plan.Status = ProductionPlanStatus.Finished;
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    // [PRODUCTION BATCH]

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
        if (plannedQuantity < 0) return null;

        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null || plan.Status == ProductionPlanStatus.Finished)
            return null;

        var temp = await _IsBOMSatisfiedAsync(plan);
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
        if (!await TrySaveChangesAsync())
            return null;

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> UpdateProductionBatchAsync(int batchId, ProductionBatchRequest request)
    {
        if (request.PlannedQuantity < 0) return null;

        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;
        if (batch.Status != ProductionBatchStatus.Planned)
            return null;

        batch.ProductionDate = request.ProductionDate;
        batch.Shift = request.Shift;
        batch.PlannedQuantity = request.PlannedQuantity;

        if (!await TrySaveChangesAsync())
            return null;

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
        var packMatExports = await materialAndPackagingService.CreatePackagingExportsAsync(batchId, batch.ProductId);

        batch.ProductionDate = DateOnly.FromDateTime(DateTime.Now);
        batch.Status = ProductionBatchStatus.InProgress;
        batch.ActualQuantity = 0;

        if (!await TrySaveChangesAsync())
            return null;

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> CancelProductionBatchAsync(int batchId, string? cancelReason)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null || batch.Status != ProductionBatchStatus.InProgress)
            return null;

        // Attempts to create material and packaging imports (re-add BOM)
        // Now no longer fails if material does not exist.
        await materialAndPackagingService.CreateMaterialImportsAsync(await CreateMaterialImportRequests(batch.ProductId, batch.Id), MaterialImportReason.BatchCanceled, batch.Id);
        await materialAndPackagingService.CreatePackagingImportsAsync(await CreatePackagaingImportRequests(batch.ProductId, batch.Id), PackagingImportReason.BatchCanceled, batch.Id);

        batch.Status = ProductionBatchStatus.Canceled;
        batch.CanceledAt = DateTime.Now;
        batch.CancelReason = cancelReason;
        if (!await TrySaveChangesAsync())
            return null;

        return new ProductionBatchResponse(batch);
    }

    public async Task<ProductionBatchResponse?> CompleteProductionBatchAsync(int batchId, int? actualQuantity)
    {
        if (actualQuantity < 0) return null;

        var batch = await context.ProductionBatches.Include(b => b.Product).FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;

        var dateNow = DateOnly.FromDateTime(DateTime.Now);
        var inventoryRequest = new GoodsInventoryRequest
        {
            ProductId = batch.ProductId,
            ProductionBatchId = batch.Id,
            Quantity = actualQuantity ?? batch.PlannedQuantity,
            ProductionDate = dateNow,
            PreservationEndDate = dateNow.AddDays(batch.Product.PreservationDurationInDays)
        };

        using (var transaction = await context.Database.BeginTransactionAsync())
        {
            try
            {
                var invResponse = await inventoryService.CreateGoodsInventory(inventoryRequest);
                if (invResponse is null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }

                var materialExports = await materialAndPackagingService.CreateMaterialExportsAsync(batchId, batch.ProductId);
                if (materialExports is null)
                {
                    await transaction.RollbackAsync();
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                await transaction.RollbackAsync();
                return null;
            }
        }

        batch.Status = ProductionBatchStatus.Finished;
        batch.ActualQuantity = actualQuantity ?? batch.PlannedQuantity;
        if (!await TrySaveChangesAsync())
            return null;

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
        if (!await TrySaveChangesAsync())
            return false;

        return true;
    }

    private async Task<int> _getPlanRemainingItemsAsync(ProductionPlan productionPlan)
    {
        var count = await context.ProductionBatches.Where(b => b.ProductionPlanId == productionPlan.Id && b.Status != ProductionBatchStatus.Canceled).SumAsync(b => b.ActualQuantity);
        return productionPlan.PlannedQuantity - count;
    }

    // [BOM]

    public async Task<BOMResponse?> GetBOMByIdAsync(int bomId)
    {
        var bom = await context.BOMs.FirstOrDefaultAsync(b => b.Id == bomId);
        return bom is null ? null : new BOMResponse(bom);
    }

    public async Task<bool?> IsBOMSatisfiedAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null) return null;

        return await _IsBOMSatisfiedAsync(plan);
    }

    private async Task<bool?> _IsBOMSatisfiedAsync(ProductionPlan plan)
    {
        var boms = await context.BOMs.Where(b => b.ProductId == plan.ProductId).ToListAsync();
        if (boms.Count == 0) return null;

        var finished = await _getPlanRemainingItemsAsync(plan);
        var remaining = Math.Max(0, plan.PlannedQuantity - finished);

        if (remaining > 0)
            foreach (var bom in boms)
            {
                decimal? materials;
                if (bom.IsMaterial)
                {
                    if (bom.MaterialId is null) return null;

                    var export = await context.MaterialExports.Where(me => me.MaterialId == bom.MaterialId).SumAsync(me => me.Quantity);
                    var import = await context.MaterialImports.Where(mi => mi.MaterialId == bom.MaterialId).SumAsync(mi => mi.Quantity);
                    materials = Math.Max(0, import - export);
                }
                else
                {
                    if (bom.PackagingMaterialId is null) return null;

                    var export = await context.PackagingExports.Where(me => me.PackagingMaterialId == bom.PackagingMaterialId).SumAsync(me => me.Quantity);
                    var import = await context.PackagingImports.Where(mi => mi.PackagingMaterialId == bom.PackagingMaterialId).SumAsync(mi => mi.Quantity);
                    materials = Math.Max(0, import - export);
                }
                if (materials is null) return false;

                var required = remaining * bom.QuantityPerUnit;
                if (required > materials) return false;
            }

        return true;
    }

    public async Task<QueryResponse<BOMResponse>?> QueryBOMsAsync(QuerySpecification<BOM> spec) // NOTE: Controller enforces productId filter
    {
        var response = await QueryResponse<BOMResponse>.CreateAsync(context.BOMs, spec, b => new BOMResponse(b));
        return response;
    }

    public async Task<List<BOMResponse>?> AddOrUpdateBOMsAsync(int productId, List<BOMRequest> requests)
    {
        if (!await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var existingBoms = await context.BOMs.Where(b => b.ProductId == productId).ToListAsync();

        var boms = new List<BOM>();
        foreach (var r in requests)
        {
            var bom = new BOM
            {
                ProductId = productId,
                QuantityPerUnit = r.QuantityPerUnit,
            };

            if (r.IsMaterial)
            {
                if (!await context.Materials.AnyAsync(m => m.Id == r.OriginId))
                    continue;
                var temp = existingBoms.FirstOrDefault(b => b.MaterialId == r.OriginId);
                if (temp is not null)
                    context.BOMs.Remove(temp);

                bom.MaterialId = r.OriginId;
                bom.IsMaterial = true;
            }
            else
            {
                if (!await context.PackagingMaterials.AnyAsync(pm => pm.Id == r.OriginId))
                    continue;
                var temp = existingBoms.FirstOrDefault(b => b.PackagingMaterialId == r.OriginId);
                if (temp is not null)
                    context.BOMs.Remove(temp);

                bom.PackagingMaterialId = r.OriginId;
                bom.IsMaterial = false;
            }

            boms.Add(bom);
        }

        context.BOMs.AddRange(boms);
        if (!await TrySaveChangesAsync())
            return null;

        var response = boms.Select(b => new BOMResponse(b)).ToList();

        return response;
    }

    public async Task<List<MaterialImportRequest>> CreateMaterialImportRequests(int productId, int batchId)
    {
        var importRequests = new List<MaterialImportRequest>();
        var dateNow = DateOnly.FromDateTime(DateTime.Now);

        var boms = await context.BOMs.Where(b => b.ProductId == productId && b.IsMaterial == true).ToListAsync();
        foreach (var b in boms)
        {
            if (!b.IsMaterial || b.MaterialId is null) continue; // sanity check
            var importRequest = new MaterialImportRequest
            {
                MaterialId = b.MaterialId ?? -1,
                Quantity = b.QuantityPerUnit,
                ImportCost = 0,
                ImportDate = dateNow,
                Note = $"Batch #{batchId} cancelation reimport.",
            };

            importRequests.Add(importRequest);
        }

        return importRequests;
    }

    public async Task<List<PackagingImportRequest>> CreatePackagaingImportRequests(int productId, int batchId)
    {
        var boms = await context.BOMs.Where(b => b.ProductId == productId && b.IsMaterial == false).ToListAsync();

        var importRequests = new List<PackagingImportRequest>();
        var dateNow = DateOnly.FromDateTime(DateTime.Now);

        foreach (var b in boms)
        {
            if (b.IsMaterial) continue; // sanity check
            var importRequest = new PackagingImportRequest
            {
                PackagingMaterialId = b.PackagingMaterialId ?? -1,
                OriginId = b.Id,
                Quantity = decimal.ToInt32(b.QuantityPerUnit),
                ImportDate = dateNow,
            };

            importRequests.Add(importRequest);
        }

        return importRequests;
    }

    // PRODUCTION LABOR

    public async Task<QueryResponse<ProductionLaborResponse>?> GetLaborsAsync(int batchId, PagingRequest pageInfo)
    {
        if (!await context.ProductionBatches.AnyAsync(b => b.Id == batchId))
            return null;

        var list = context.ProductionLabors.Where(l => l.ProductionBatchId == batchId);
        return await QueryResponse<ProductionLaborResponse>.CreateAsync(list, pageInfo, l => new ProductionLaborResponse(l));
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
        if (!await TrySaveChangesAsync())
            return null;

        var response = labors.Select(l => new ProductionLaborResponse(l)).ToList();

        return response;
    }
}