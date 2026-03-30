namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Entities;

//[Authorize(Roles = "Production")]
[Route("api/production")]
[ApiController]
public class ProductionController(IProductionService productionService) : ControllerBase
{
    private readonly IProductionService _productionService = productionService;

    [HttpGet("plan/{planId:int}/remaining")]
    public async Task<IActionResult> GetPlanRemaining(int planId)
    {
        var remaining = await _productionService.GetPlansRemainingItemsAsync(planId);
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

    [HttpGet("plan")]
    public async Task<ActionResult<QueryResponse<ProdPlanResponse>>> QueryPlans(
        int pageIndex = 1,
        int pageSize = 10,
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
        List<string> queryableProperties = ["Id", "ProductId", "Status", "PlannedQuantity", "Shift", "StartDate", "EndDate"];
        if (sortBy is not null && !queryableProperties.Contains(sortBy))
            sortBy = null;

        var spec = new QuerySpecification<ProductionPlan>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? queryableProperties[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (productId is not null)
            spec.Filter = pl => pl.ProductId == productId;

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
            spec.Filters.Add(pl => pl.Shift.Contains(shift, StringComparison.OrdinalIgnoreCase));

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
        var plan = await _productionService.QueryPlanByIdAsync(planId);
        if (plan is null)
            return BadRequest("Plan does not exist.");
        return Ok(plan);
    }

    [HttpPut("plan")]
    public async Task<IActionResult> CreateProductionPlan(ProductionPlanRequest request)
    {
        var plan = await _productionService.CreateProductionPlanAsync(request);
        return Ok(plan);
    }

    [HttpPost("plan/{planId:int}")]
    public async Task<IActionResult> UpdateProductionPlan(int planId, ProductionPlanRequest request)
    {
        var newPlan = await _productionService.UpdateProductionPlanAsync(planId, request);
        if (newPlan is null)
            return BadRequest("Production plan does not exist.");
        return Ok(newPlan);
    }

    [HttpDelete("plan/{planId:int}")]
    public async Task<IActionResult> DeleteProductionPlan(int planId)
    {
        var result = await _productionService.DeleteProductionPlanAsync(planId);
        if (!result)
            return BadRequest("Production plan does not exist.");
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

    [HttpGet("batch/{batchId:int}/create")]
    public async Task<IActionResult> CreateBatch(int batchId, [FromQuery] int plannedQuantity)
    {
        var batch = await _productionService.CreateProductionBatchAsync(batchId, plannedQuantity);
        if (batch is null)
            return BadRequest("Production batch does not exist.");
        return Ok(batch);
    }

    [HttpPost("batch/{batchId:int}")]
    public async Task<IActionResult> UpdateProductionBatch(int batchId, ProductionBatchRequest request)
    {
        var batch = await _productionService.UpdateProductionBatchAsync(batchId, request);
        if (batch is null)
            return BadRequest("Production batch does not exist.");
        return Ok(batch);
    }

    [HttpGet("batch/{batchId:int}/start")]
    public async Task<IActionResult> StartBatch(int batchId)
    {
        var batch = await _productionService.StartProductionBatchAsync(batchId);
        if (batch is null)
            return BadRequest("Cannot start production batch.");
        return Ok(batch);
    }

    [HttpGet("batch/{batchId:int}/cancel")]
    public async Task<IActionResult> CancelBatch(int batchId, [FromQuery] string? cancelReason)
    {
        var batch = await _productionService.CancelProductionBatchAsync(batchId, cancelReason);
        if (batch is null)
            return BadRequest("Cannot cancel production batch.");
        return Ok(batch);
    }

    [HttpGet("batch/{batchId:int}/complete")]
    public async Task<IActionResult> CompleteBatch(int batchId, [FromQuery] int? actualQuantity)
    {
        var batch = await _productionService.CompleteProductionBatchAsync(batchId, actualQuantity);
        if (batch is null)
            return BadRequest("Cannot complete production batch.");
        return Ok(batch);
    }


    [HttpDelete("batch/{batchId:int}")]
    public async Task<IActionResult> DeleteProductionBatch(int batchId)
    {
        var result = await _productionService.DeleteProductionBatchAsync(batchId);
        if (!result)
            return BadRequest("Production batch does not exist.");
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

    [HttpGet("bom/{productId:int}")]
    public async Task<IActionResult> GetBOMs(int productId, [FromQuery] PagingRequest pageInfo)
    {
        var boms = await _productionService.GetBOMsAsync(productId, pageInfo);
        if (boms is null)
            return BadRequest("Product does not exist.");
        return Ok(boms);
    }

    [HttpPost("bom/{productId:int}")]
    public async Task<IActionResult> UpdateBOMs(int productId, List<BOMRequest> request)
    {
        var newBoms = await _productionService.UpdateBOMsAsync(productId, request);
        if (newBoms is null)
            return BadRequest("Product does not exist.");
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
        var newLabors = await _productionService.UpdateLaborsAsync(batchId, request);
        if (newLabors is null)
            return BadRequest("Production batch does not exist.");
        return Ok(newLabors);
    }
}