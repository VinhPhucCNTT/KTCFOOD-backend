namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Entities;
using Backend.Data;

[Authorize(Roles = "Production")]
[Route("api/production")]
[ApiController]
public class ProductionController(IProductionService productionService, AppDbContext dbContext) : ControllerBase
{
    private readonly IProductionService _productionService = productionService;

    [HttpGet("plan/{planId:int}/remaining")]
    public async Task<IActionResult> GetPlanRemaining(int planId)
    {
        var remaining = await _productionService.GetPlanRemainingItemsAsync(planId);
        if (remaining is null)
            return BadRequest("Plan does not exist");
        return Ok(remaining);
    }

    [HttpGet("plan/{planId:int}/check-finished")]
    public async Task<IActionResult> CheckIsPlanFinished(int planId)
    {
        bool response = await _productionService.IsProductionPlanFinishedAsync(planId);
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("plan")]
    public async Task<ActionResult<QueryResponse<ProductionPlanResponse>>> QueryPlans(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        int? productId = null,
        int? plannedQuantity = null,
        int? plannedQuantityMin = null,
        int? plannedQuantityMax = null,
        string? shift = null,
        DateTime? startDate = null,
        DateTime? startDateMin = null,
        DateTime? startDateMax = null,
        DateTime? endDate = null,
        DateTime? endDateMin = null,
        DateTime? endDateMax = null
    )
    {
        List<string> sortable =
            ["Id", "ProductId", "Status", "PlannedQuantity",
            "Shift", "StartDate", "EndDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<ProductionPlan>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (productId is not null)
            spec.Filters.Add(pl => pl.ProductId == productId);

        if (plannedQuantity is not null)
            spec.Filters.Add(pl => pl.PlannedQuantity == plannedQuantity);
        else
        {
            if (plannedQuantityMin is not null)
                spec.Filters.Add(pl => pl.PlannedQuantity >= plannedQuantityMin);
            if (plannedQuantityMax is not null)
                spec.Filters.Add(pl => pl.PlannedQuantity <= plannedQuantityMax);
        }

        if (!string.IsNullOrEmpty(shift))
            spec.Filters.Add(pl => pl.Shift.Contains(shift, stringComparison));

        if (startDate is not null)
            spec.Filters.Add(pl => pl.StartDate == startDate);
        else
        {
            if (startDateMin is not null)
                spec.Filters.Add(pl => pl.StartDate >= startDateMin);
            if (startDateMax is not null)
                spec.Filters.Add(pl => pl.StartDate <= startDateMax);
        }

        if (endDate is not null)
            spec.Filters.Add(pl => pl.EndDate == endDate);
        else
        {
            if (endDateMin is not null)
                spec.Filters.Add(pl => pl.EndDate >= endDateMin);
            if (endDateMax is not null)
                spec.Filters.Add(pl => pl.EndDate <= endDateMax);
        }

        var results = await _productionService.QueryPlansAsync(spec);
        return Ok(results);
    }

    [HttpGet("plan/{planId:int}")]
    public async Task<IActionResult> GetPlanById(int planId)
    {
        var plan = await _productionService.GetProductionPlanByIdAsync(planId);
        if (plan is null)
            return BadRequest("Plan does not exist.");
        return Ok(plan);
    }

    [HttpPut("plan")]
    public async Task<IActionResult> CreateProductionPlan(ProductionPlanRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var plan = await _productionService.CreateProductionPlanAsync(request);
        if (plan is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create production plan (internal error).");
        }

        await transaction.CommitAsync();
        return Ok(plan);
    }

    [HttpPost("plan/{planId:int}")]
    public async Task<IActionResult> UpdateProductionPlan(int planId, ProductionPlanRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newPlan = await _productionService.UpdateProductionPlanAsync(planId, request);
        if (newPlan is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Production plan does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(newPlan);
    }

    [HttpPost("plan/{planId:int}/complete")]
    public async Task<IActionResult> CompleteProductionPlan(int planId) // To manually complete plan (shouldn't have to do this)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _productionService.CompleteProductionPlanAsync(planId);
        if (!response)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot manually complete production plan.");
        }

        await transaction.CommitAsync();
        return Ok();
    }

    [HttpDelete("plan/{planId:int}")]
    public async Task<IActionResult> DeleteProductionPlan(int planId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _productionService.DeleteProductionPlanAsync(planId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Production plan does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }


    [HttpGet("batch/plan/{planId:int}")]
    public async Task<IActionResult> GetPlanBatches(int planId)
    {
        var batches = await _productionService.GetProductionPlanBatchesAsync(planId);
        if (batches is null)
            return BadRequest("Plan does not exist");
        return Ok(batches);
    }

    [AllowAnonymous]
    [HttpGet("batch")]
    public async Task<ActionResult<QueryResponse<ProductionBatchResponse>>> QueryBatches(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        int? productId = null,
        int? planId = null,
        ProductionBatchStatus? status = null,
        string? cancelReason = null,
        string? shift = null,
        int? plannedQuantity = null,
        int? plannedQuantityMin = null,
        int? plannedQuantityMax = null,
        int? actualQuantity = null,
        int? actualQuantityMin = null,
        int? actualQuantityMax = null,
        DateOnly? productionDate = null,
        DateOnly? productionDateMin = null,
        DateOnly? productionDateMax = null,
        DateTime? createdAt = null,
        DateTime? createdAtMin = null,
        DateTime? createdAtMax = null,
        DateTime? canceledAt = null,
        DateTime? canceledAtMin = null,
        DateTime? canceledAtMax = null)
    {
        List<string> sortable =
            ["Id", "ProductId", "ProducitonDate", "ProductionPlanId",
            "Shift", "PlannedQuantity", "ActualQuantity", "CreatedAt",
            "Status", "CanceledAt", "CancelReason"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<ProductionBatch>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (productId is not null)
            spec.Filters.Add(b => b.ProductId == productId);

        if (planId is not null)
            spec.Filters.Add(b => b.ProductionPlanId == planId);

        if (status is not null)
            spec.Filters.Add(b => b.Status == status);

        if (!string.IsNullOrEmpty(cancelReason))
            spec.Filters.Add(b => b.CancelReason != null && b.CancelReason.Contains(cancelReason, stringComparison));

        if (!string.IsNullOrEmpty(shift))
            spec.Filters.Add(b => b.Shift.Contains(shift, stringComparison));

        if (plannedQuantity is not null)
            spec.Filters.Add(b => b.PlannedQuantity == plannedQuantity);
        else
        {
            if (plannedQuantityMin is not null)
                spec.Filters.Add(b => b.PlannedQuantity >= plannedQuantityMin);
            if (plannedQuantityMax is not null)
                spec.Filters.Add(b => b.PlannedQuantity <= plannedQuantityMax);
        }

        if (actualQuantity is not null)
            spec.Filters.Add(b => b.ActualQuantity == actualQuantity);
        else
        {
            if (actualQuantityMin is not null)
                spec.Filters.Add(b => b.ActualQuantity >= actualQuantityMin);
            if (actualQuantityMax is not null)
                spec.Filters.Add(b => b.ActualQuantity <= actualQuantityMax);
        }

        if (productionDate is not null)
            spec.Filters.Add(b => b.ProductionDate == productionDate);
        else
        {
            if (productionDateMin is not null)
                spec.Filters.Add(b => b.ProductionDate >= productionDateMin);
            if (productionDateMax is not null)
                spec.Filters.Add(b => b.ProductionDate <= productionDateMax);
        }

        if (createdAt is not null)
            spec.Filters.Add(b => b.CreatedAt == createdAt);
        else
        {
            if (createdAtMin is not null)
                spec.Filters.Add(b => b.CreatedAt >= createdAtMin);
            if (createdAtMax is not null)
                spec.Filters.Add(b => b.CreatedAt <= createdAtMax);
        }

        if (canceledAt is not null)
            spec.Filters.Add(b => b.CanceledAt == canceledAt);
        else
        {
            if (canceledAtMin is not null)
                spec.Filters.Add(b => b.CanceledAt >= canceledAtMin);
            if (canceledAtMax is not null)
                spec.Filters.Add(b => b.CanceledAt <= canceledAtMax);
        }

        var results = await _productionService.QueryBatchesAsync(spec);
        return Ok(results);
    }

    [HttpGet("batch/{batchId:int}")]
    public async Task<IActionResult> GetBatchById(int batchId)
    {
        var batch = await _productionService.GetProductionBatchByIdAsync(batchId);
        if (batch is null)
            return BadRequest("Batch does not exist.");
        return Ok(batch);
    }


    [HttpPut("batch/{planId:int}")]
    public async Task<IActionResult> CreateBatch(int planId, [FromQuery] int plannedQuantity)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var batch = await _productionService.CreateProductionBatchAsync(planId, plannedQuantity);
        if (batch is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create production batch.");
        }

        await transaction.CommitAsync();
        return Ok(batch);
    }

    [HttpPost("batch/{batchId:int}")]
    public async Task<IActionResult> UpdateBatch(int batchId, ProductionBatchRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var batch = await _productionService.UpdateProductionBatchAsync(batchId, request);
        if (batch is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Production batch does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(batch);
    }

    [HttpPost("batch/{batchId:int}/start")]
    public async Task<IActionResult> StartBatch(int batchId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var batch = await _productionService.StartProductionBatchAsync(batchId);
        if (batch is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot start production batch.");
        }

        await transaction.CommitAsync();
        return Ok(batch);
    }

    [HttpPost("batch/{batchId:int}/cancel")]
    public async Task<IActionResult> CancelBatch(int batchId, [FromQuery] string? cancelReason)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var batch = await _productionService.CancelProductionBatchAsync(batchId, cancelReason);
        if (batch is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot cancel production batch.");
        }

        await transaction.CommitAsync();
        return Ok(batch);
    }

    [HttpPost("batch/{batchId:int}/complete")]
    public async Task<IActionResult> CompleteBatch(int batchId, [FromQuery] int? actualQuantity)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var batch = await _productionService.CompleteProductionBatchAsync(batchId, actualQuantity);
        if (batch is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot complete production batch.");
        }

        await transaction.CommitAsync();
        return Ok(batch);
    }


    [HttpDelete("batch/{batchId:int}")]
    public async Task<IActionResult> DeleteProductionBatch(int batchId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var result = await _productionService.DeleteProductionBatchAsync(batchId);
        if (!result)
        {
            await transaction.RollbackAsync();
            return BadRequest("Production batch does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }


    [HttpGet("bom/check-satisfied/{planId:int}")]
    public async Task<IActionResult> IsBOMSatisfied(int planId)
    {
        var response = await _productionService.IsBOMSatisfiedAsync(planId);
        if (response is null)
            return BadRequest("Production plan or BOM does not exist.");
        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet("bom")]
    public async Task<ActionResult<QueryResponse<BOMResponse>>> QueryBOMs(
        int pageIndex = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? sortOrder = null,
        int? productId = null,
        bool? isMaterial = null,
        int? materialId = null,
        int? packagingMaterialId = null,
        decimal? quantity = null,
        decimal? quantityMin = null,
        decimal? quantityMax = null)
    {
        List<string> sortable =
            ["Id", "ProductId", "IsMaterial", "MaterialId",
            "PackagingMaterialId", "QuantityPerUnit"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var spec = new QuerySpecification<BOM>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (productId is not null)
            spec.Filters.Add(b => b.ProductId == productId);

        if (isMaterial is not null)
            spec.Filters.Add(b => b.IsMaterial == isMaterial);

        if (materialId is not null && (isMaterial is null || isMaterial == true))
            spec.Filters.Add(b => b.MaterialId == materialId);

        if (packagingMaterialId is not null && (isMaterial is null || isMaterial == false))
            spec.Filters.Add(b => b.PackagingMaterialId == packagingMaterialId);

        if (quantity is not null)
            spec.Filters.Add(b => b.QuantityPerUnit == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(b => b.QuantityPerUnit >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(b => b.QuantityPerUnit <= quantityMax);
        }

        var results = await _productionService.QueryBOMsAsync(spec);
        return Ok(results);
    }

    [HttpGet("bom/{bomId:int}")]
    public async Task<IActionResult> GetBOMById(int bomId)
    {
        var bom = await _productionService.GetBOMByIdAsync(bomId);
        if (bom is null)
            return BadRequest("BOM does not exist");
        return Ok(bom);
    }

    [HttpPut("bom/{productId:int}")]
    public async Task<IActionResult> AddOrUpdateBOMs(int productId, List<BOMRequest> request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newBoms = await _productionService.AddOrUpdateBOMsAsync(productId, request);
        if (newBoms is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot update boms.");
        }

        await transaction.CommitAsync();
        return Ok(newBoms);
    }


    [HttpGet("labor/{batchId:int}")]
    public async Task<IActionResult> GetLabors(int batchId, [FromQuery] PagingRequest pageInfo)
    {
        var labors = await _productionService.GetLaborsAsync(batchId, pageInfo);
        if (labors is null)
            return BadRequest("Production batch does not exist.");
        return Ok(labors);
    }

    [HttpPost("labor/{batchId:int}")]
    public async Task<IActionResult> UpdateLabors(int batchId, List<LaborRequest> request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var newLabors = await _productionService.UpdateLaborsAsync(batchId, request);
        if (newLabors is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Production batch does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(newLabors);
    }
}