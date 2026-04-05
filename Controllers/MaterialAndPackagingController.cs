namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Entities;
using Backend.Data;

[Authorize(Roles = "MaterialAndPackaging")]
[Route("api/material-and-packaging")]
[ApiController]
public class MaterialAndPackagingController(IMaterialAndPackagingService materialAndPackagingService, AppDbContext dbContext) : ControllerBase
{
    private readonly IMaterialAndPackagingService _materialAndPackagingService = materialAndPackagingService;

    [HttpGet("material/import/{importId:int}")]
    public async Task<IActionResult> GetMaterialImportById(int importId)
    {
        var import = await _materialAndPackagingService.GetMaterialImportByIdAsync(importId);
        if (import is null)
            return BadRequest("Material import does not exist.");
        return Ok(import);
    }

    [AllowAnonymous]
    [HttpGet("material/import")]
    public async Task<ActionResult<QueryResponse<MaterialImportResponse>>> QueryMaterialImports(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        int? materialId = null,
        MaterialImportReason? importReason = null,
        int? supplierId = null,
        int? productionBatchId = null,
        string? status = null,
        decimal? quantity = null,
        decimal? quantityMin = null,
        decimal? quantityMax = null,
        decimal? importCost = null,
        decimal? importCostMin = null,
        decimal? importCostMax = null,
        DateOnly? importDate = null,
        DateOnly? importDateMin = null,
        DateOnly? importDateMax = null)
    {
        List<string> sortable =
            ["Id", "MaterialId", "ImportReason", "SupplierId", "ProductionBatchId",
             "Quantity", "ImportCost", "ImportDate", "Status"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<MaterialImport>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (materialId is not null)
            spec.Filters.Add(im => im.MaterialId == materialId);

        if (importReason is not null)
            spec.Filters.Add(im => im.ImportReason == importReason);

        if (supplierId is not null)
            spec.Filters.Add(im => im.SupplierId == supplierId);

        if (productionBatchId is not null)
            spec.Filters.Add(im => im.ProductionBatchId == productionBatchId);

        if (!string.IsNullOrEmpty(status))
            spec.Filters.Add(im => im.Status.Contains(status, stringComparison));

        if (quantity is not null)
            spec.Filters.Add(im => im.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(im => im.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(im => im.Quantity <= quantityMax);
        }

        if (importCost is not null)
            spec.Filters.Add(im => im.ImportCost == importCost);
        else
        {
            if (importCostMin is not null)
                spec.Filters.Add(im => im.ImportCost >= importCostMin);
            if (importCostMax is not null)
                spec.Filters.Add(im => im.ImportCost <= importCostMax);
        }

        if (importDate is not null)
            spec.Filters.Add(im => im.ImportDate == importDate);
        else
        {
            if (importDateMin is not null)
                spec.Filters.Add(im => im.ImportDate >= importDateMin);
            if (importDateMax is not null)
                spec.Filters.Add(im => im.ImportDate <= importDateMax);
        }

        var results = await _materialAndPackagingService.QueryMaterialImportsAsync(spec);
        return Ok(results);
    }

    [HttpPut("material/import")]
    public async Task<IActionResult> CreateMaterialImports(List<MaterialImportRequest> request, [FromQuery] MaterialImportReason importReason, [FromQuery] int? originId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var list = await _materialAndPackagingService.CreateMaterialImportsAsync(request, importReason, originId);
        if (list is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create import.");
        }

        await transaction.CommitAsync();
        return Ok(list);
    }

    [HttpGet("material/export/{exportId:int}")]
    public async Task<IActionResult> GetMaterialExportById(int exportId)
    {
        var export = await _materialAndPackagingService.GetMaterialExportByIdAsync(exportId);
        if (export is null)
            return BadRequest("Material export does not exist.");
        return Ok(export);
    }

    [AllowAnonymous]
    [HttpGet("material/export")]
    public async Task<ActionResult<QueryResponse<MaterialExportResponse>>> QueryMaterialExports(
        int pageIndex = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? sortOrder = null,
        int? materialId = null,
        int? productionBatchId = null,
        decimal? quantity = null,
        decimal? quantityMin = null,
        decimal? quantityMax = null,
        DateOnly? exportDate = null,
        DateOnly? exportDateMin = null,
        DateOnly? exportDateMax = null)
    {
        List<string> sortable =
            ["Id", "MaterialId", "ProductionBatchId", "Quantity", "ExportDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var spec = new QuerySpecification<MaterialExport>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (materialId is not null)
            spec.Filters.Add(me => me.MaterialId == materialId);

        if (productionBatchId is not null)
            spec.Filters.Add(me => me.ProductionBatchId == productionBatchId);

        if (quantity is not null)
            spec.Filters.Add(me => me.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(me => me.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(me => me.Quantity <= quantityMax);
        }

        if (exportDate is not null)
            spec.Filters.Add(me => me.ExportDate == exportDate);
        else
        {
            if (exportDateMin is not null)
                spec.Filters.Add(me => me.ExportDate >= exportDate);
            if (exportDateMax is not null)
                spec.Filters.Add(me => me.ExportDate <= exportDate);
        }

        var results = await _materialAndPackagingService.QueryMaterialExportsAsync(spec);
        return Ok(results);
    }

    [HttpPut("material/export")]
    public async Task<IActionResult> CreateMaterialExports([FromQuery] int batchId, [FromQuery] int productId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var list = await _materialAndPackagingService.CreateMaterialExportsAsync(batchId, productId);
        if (list is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create export.");
        }

        await transaction.CommitAsync();
        return Ok(list);
    }

    [HttpGet("material/{materialId:int}/quantity")]
    public async Task<IActionResult> GetMaterialAvailableQuantity(int materialId)
    {
        var quantity = await _materialAndPackagingService.GetMaterialAvailableQuantity(materialId);
        if (quantity is null)
            return BadRequest("Material does not exist.");
        return Ok(quantity);
    }

    [HttpGet("material/{materialId:int}")]
    public async Task<IActionResult> GetMaterialById(int materialId)
    {
        var material = await _materialAndPackagingService.GetMaterialByIdAsync(materialId);
        if (material is null)
            return BadRequest("Material does not exist.");
        return Ok(material);
    }

    [AllowAnonymous]
    [HttpGet("material")]
    public async Task<ActionResult<QueryResponse<MaterialResponse>>> QueryMaterials(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        string? name = null,
        string? unit = null,
        string? type = null,
        string? note = null)
    {
        List<string> sortable =
            ["Id", "Name", "Unit", "Type", "Note"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<Material>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (!string.IsNullOrEmpty(name))
            spec.Filters.Add(m => m.Name.Contains(name, stringComparison));

        if (!string.IsNullOrEmpty(unit))
            spec.Filters.Add(m => m.Unit.Contains(unit, stringComparison));

        if (!string.IsNullOrEmpty(type))
            spec.Filters.Add(m => m.Type.Contains(type, stringComparison));

        if (!string.IsNullOrEmpty(note))
            spec.Filters.Add(m => m.Note.Contains(note, stringComparison));

        var results = await _materialAndPackagingService.QueryMaterialsAsync(spec);
        return Ok(results);
    }

    [HttpPut("material")]
    public async Task<IActionResult> CreateMaterial(MaterialRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.CreateMaterialAsync(request);
        if (response is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create material.");
        }

        await transaction.CommitAsync();
        return Ok(response);
    }

    [HttpPost("material/{materialId:int}")]
    public async Task<IActionResult> UpdateMaterial(int materialId, MaterialRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.UpdateMaterialAsync(materialId, request);
        if (response is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Material does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(response);
    }

    [HttpDelete("material/{materialId:int}")]
    public async Task<IActionResult> DeleteMaterial(int materialId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.RemoveMaterialAsync(materialId);
        if (!response)
        {
            await transaction.RollbackAsync();
            return BadRequest("Material does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }


    [HttpGet("packaging/import/{importId:int}")]
    public async Task<IActionResult> GetPackagingImportById(int importId)
    {
        var import = await _materialAndPackagingService.GetPackagingImportByIdAsync(importId);
        if (import is null)
            return BadRequest("Packaging material import does not exist.");
        return Ok(import);
    }

    [AllowAnonymous]
    [HttpGet("packaging/import")]
    public async Task<ActionResult<QueryResponse<PackagingImportResponse>>> QueryPackagingImports(
        int pageIndex = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? sortOrder = null,
        int? packagingMaterialId = null,
        PackagingImportReason? importReason = null,
        int? supplierId = null,
        int? productionBatchId = null,
        int? quantity = null,
        int? quantityMin = null,
        int? quantityMax = null,
        decimal? importCost = null,
        decimal? importCostMin = null,
        decimal? importCostMax = null,
        DateOnly? importDate = null,
        DateOnly? importDateMin = null,
        DateOnly? importDateMax = null)
    {
        List<string> sortable =
            ["Id", "PackagingMaterialId", "ImportReason", "SupplierId", "ProductionBatchId", "Quantity", "ImportDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var spec = new QuerySpecification<PackagingImport>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (packagingMaterialId is not null)
            spec.Filters.Add(pi => pi.PackagingMaterialId == packagingMaterialId);

        if (importReason is not null)
            spec.Filters.Add(pi => pi.ImportReason == importReason);

        if (supplierId is not null)
            spec.Filters.Add(pi => pi.SupplierId == supplierId);

        if (productionBatchId is not null)
            spec.Filters.Add(pi => pi.ProductionBatchId == productionBatchId);

        if (quantity is not null)
            spec.Filters.Add(pi => pi.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(pi => pi.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(pi => pi.Quantity <= quantityMax);
        }

        if (importCost is not null)
            spec.Filters.Add(pi => pi.ImportCost == importCost);
        else
        {
            if (importCostMin is not null)
                spec.Filters.Add(pi => pi.ImportCost >= importCostMin);
            if (importCostMax is not null)
                spec.Filters.Add(pi => pi.ImportCost <= importCostMax);
        }

        if (importDate is not null)
            spec.Filters.Add(pi => pi.ImportDate == importDate);
        else
        {
            if (importDateMin is not null)
                spec.Filters.Add(pi => pi.ImportDate >= importDateMin);
            if (importDateMax is not null)
                spec.Filters.Add(pi => pi.ImportDate <= importDateMax);
        }

        var results = await _materialAndPackagingService.QueryPackagingMaterialImportsAsync(spec);
        return Ok(results);
    }

    [HttpPut("packaging/import")]
    public async Task<IActionResult> CreatePackagingImports(List<PackagingImportRequest> request, [FromQuery] PackagingImportReason importReason, [FromQuery] int? originId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var list = await _materialAndPackagingService.CreatePackagingImportsAsync(request, importReason, originId);
        if (list is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create import");
        }

        await transaction.CommitAsync();
        return Ok(list);
    }

    [HttpGet("packaging/export/{exportId:int}")]
    public async Task<IActionResult> GetPackagingExportById(int exportId)
    {
        var export = await _materialAndPackagingService.GetPackagingExportByIdAsync(exportId);
        if (export is null)
            return BadRequest("Packaging material import does not exist.");
        return Ok(export);
    }

    [AllowAnonymous]
    [HttpGet("packaging/export")]
    public async Task<ActionResult<QueryResponse<PackagingExportResponse>>> QueryPackagingExports(
        int pageIndex = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? sortOrder = null,
        int? packagingMaterialId = null,
        int? productionBatchId = null,
        int? quantity = null,
        int? quantityMin = null,
        int? quantityMax = null,
        DateOnly? exportDate = null,
        DateOnly? exportDateMin = null,
        DateOnly? exportDateMax = null)
    {
        List<string> sortable =
            ["Id", "PackagingMaterialId", "ProductionBatchId", "Quantity", "ExportDate"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var spec = new QuerySpecification<PackagingExport>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (packagingMaterialId is not null)
            spec.Filters.Add(pi => pi.PackagingMaterialId == packagingMaterialId);

        if (productionBatchId is not null)
            spec.Filters.Add(pi => pi.ProductionBatchId == productionBatchId);

        if (quantity is not null)
            spec.Filters.Add(pi => pi.Quantity == quantity);
        else
        {
            if (quantityMin is not null)
                spec.Filters.Add(pi => pi.Quantity >= quantityMin);
            if (quantityMax is not null)
                spec.Filters.Add(pi => pi.Quantity <= quantityMax);
        }

        if (exportDate is not null)
            spec.Filters.Add(pi => pi.ExportDate == exportDate);
        else
        {
            if (exportDateMin is not null)
                spec.Filters.Add(pi => pi.ExportDate >= exportDateMin);
            if (exportDateMax is not null)
                spec.Filters.Add(pi => pi.ExportDate <= exportDateMax);
        }

        var results = await _materialAndPackagingService.QueryPackagingMaterialExportsAsync(spec);
        return Ok(results);
    }

    [HttpPut("packaging/export")]
    public async Task<IActionResult> CreatePackagingExports([FromQuery] int batchId, [FromQuery] int productId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var list = await _materialAndPackagingService.CreatePackagingExportsAsync(batchId, productId);
        if (list is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create export.");
        }

        await transaction.CommitAsync();
        return Ok(list);
    }

    [HttpGet("packaging/{packagingId:int}/quantity")]
    public async Task<IActionResult> GetPackagingAvailableQuantity(int packagingId)
    {
        var quantity = await _materialAndPackagingService.GetPackagingMaterialAvailableQuantity(packagingId);
        if (quantity is null)
            return BadRequest("Packaging does not exist.");
        return Ok(quantity);
    }

    [HttpGet("packaging/{packagingId:int}")]
    public async Task<IActionResult> GetPackagingById(int packagingId)
    {
        var packaging = await _materialAndPackagingService.GetPackagingMaterialByIdAsync(packagingId);
        if (packaging is null)
            return BadRequest("Packaging material does not exist.");
        return Ok(packaging);
    }

    [AllowAnonymous]
    [HttpGet("packaging")]
    public async Task<ActionResult<QueryResponse<PackagingMaterialResponse>>> QueryPackagingMaterials(
        int pageIndex = 1,
        int pageSize = 10,
        bool ignoreCase = true,
        string? sortBy = null,
        string? sortOrder = null,
        string? packageName = null,
        string? unit = null)
    {
        List<string> sortable =
            ["Id", "PackageName", "Unit"];
        if (sortBy is not null && !sortable.Contains(sortBy))
            sortBy = null;

        var stringComparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var spec = new QuerySpecification<PackagingMaterial>
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SortBy = sortBy ?? sortable[0],
            SortOrder = sortOrder ?? "asc"
        };

        if (!string.IsNullOrEmpty(packageName))
            spec.Filters.Add(m => m.PackageName.Contains(packageName, stringComparison));

        if (!string.IsNullOrEmpty(unit))
            spec.Filters.Add(m => m.Unit.Contains(unit, stringComparison));

        var results = await _materialAndPackagingService.QueryPackagingMaterialsAsync(spec);
        return Ok(results);
    }

    [HttpPut("packaging")]
    public async Task<IActionResult> CreatePackaging(PackagingMaterialRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.CreatePackagingMaterialAsync(request);
        if (response is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Cannot create packaging.");
        }

        await transaction.CommitAsync();
        return Ok(response);
    }

    [HttpPost("packaging/{packagingId:int}")]
    public async Task<IActionResult> UpdatePackaging(int packagingId, PackagingMaterialRequest request)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.UpdatePackagingMaterialAsync(packagingId, request);
        if (response is null)
        {
            await transaction.RollbackAsync();
            return BadRequest("Packaging does not exist.");
        }

        await transaction.CommitAsync();
        return Ok(response);
    }

    [HttpDelete("packaging/{packagingId:int}")]
    public async Task<IActionResult> DeletePackaging(int packagingId)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync();
        var response = await _materialAndPackagingService.RemovePackagingMaterialAsync(packagingId);
        if (!response)
        {
            await transaction.RollbackAsync();
            return BadRequest("Packaging does not exist.");
        }

        await transaction.CommitAsync();
        return Ok();
    }
}