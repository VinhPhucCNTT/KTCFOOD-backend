using Backend.Data;
using Backend.Entities;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services;

public class ProductionService(AppDbContext context) : IProductionService
{
    // Production Plan

    public async Task<PaginatedList<ProductionPlan>> GetPlansPaginatedAsync(int pageIndex, int pageSize)
    {
        var list = await PaginatedList<ProductionPlan>.CreateAsync(context.ProductionPlans, pageIndex, pageSize);
        return list;
    }

    public async Task<ProductionPlan?> QueryPlanByIdAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        return plan;
    }

    public async Task<ProductionPlan> CreateProductionPlanAsync(ProductionPlanDto request)
    {
        var plan = new ProductionPlan
        {
            ProductId = request.ProductId,
            PlannedQuantity = request.PlannedQuantity,
            Shift = request.Shift,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = "Waiting"
        };

        return plan;
    }

    public async Task<ProductionPlan?> UpdateProductionPlanAsync(int planId, ProductionPlanDto request)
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

    public async Task<ProductionPlan?> ExecuteProductionPlanAsync(int planId)
    {
        // Executing production plan will subtracts required materials by using its corresponding BOMs
        // => MaterialService
        throw new NotImplementedException();
    }

    public async Task<ProductionPlan?> CancelProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(b => b.Id == planId);
        if (plan is null)
            return null;
        if (plan.Status != "Executing")
            return plan;

        plan.Status = "Canceled";
        await context.SaveChangesAsync();

        // TODO: Adds back consumed materials using BOM table
        // => MaterialService

        return plan;
    }

    public async Task<ProductionBatch?> CompleteProductionPlanAsync(int planId, int? actualQuantity)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return null;

        var batch = new ProductionBatch
        {
            ProductId = plan.ProductId,
            ProductionDate = DateOnly.FromDateTime(plan.EndDate),
            Shift = plan.Shift,
            PlannedQuantity = plan.PlannedQuantity,
            ActualQuantity = actualQuantity ?? plan.PlannedQuantity,
        };

        context.ProductionBatches.Add(batch);
        plan.Status = "Completed";
        await context.SaveChangesAsync();

        return batch;
    }

    public async Task<bool> DeleteProductionPlanAsync(int planId)
    {
        var plan = await context.ProductionPlans.FirstOrDefaultAsync(p => p.Id == planId);
        if (plan is null)
            return false;

        context.ProductionPlans.Remove(plan);
        await context.SaveChangesAsync();

        return true;
    }

    // Production Batch

    public async Task<PaginatedList<ProductionBatch>> GetBatchesPaginatedAsync(int pageIndex, int pageSize)
    {
        var list = await PaginatedList<ProductionBatch>.CreateAsync(context.ProductionBatches, pageIndex, pageSize);
        return list;
    }

    public async Task<ProductionBatch?> QueryBatchByIdAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        return batch;

    }

    public async Task<ProductionBatch?> UpdateProductionBatchAsync(int batchId, ProductionBatchDto request)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return null;

        return batch;
    }

    public async Task<bool> DeleteProductionBatchAsync(int batchId)
    {
        var batch = await context.ProductionBatches.FirstOrDefaultAsync(b => b.Id == batchId);
        if (batch is null)
            return false;

        context.ProductionBatches.Remove(batch);
        await context.SaveChangesAsync();

        return true;
    }

    // BOM

    public async Task<List<BOM>?> GetBOMsAsync(int productId)
    {
        if (!await context.Products.AnyAsync(p => p.Id == productId))
            return null;

        var list = context.BOMs.Where(b => b.ProductId == productId);
        return await list.ToListAsync();
    }

    public async Task<List<BOM>?> UpdateBOMsAsync(int productId, List<BOMDto> requests)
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

    // Production labor

    public async Task<List<ProductionLabor>?> GetLaborsAsync(int batchId)
    {
        if (!await context.ProductionBatches.AnyAsync(b => b.Id == batchId))
            return null;

        var list = context.ProductionLabors.Where(l => l.BatchId == batchId);
        return await list.ToListAsync();
    }

    public async Task<List<ProductionLabor>?> UpdateLaborsAsync(int batchId, List<LaborDto> requests)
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

    private string CheckProductionPlanStatus(ProductionPlanDto request)
    {
        // REQUIRES:
        // - FinishedProductInventories: Check for product stock
        // - BOMs: Check for material requirement (DONE)
        // - Materials: Check for material availability
        throw new NotImplementedException();
    }
}