namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Backend.Entities;

//[Authorize(Roles = "MaterialAndPackaging")]
[Route("api/material-and-packaging")]
[ApiController]
public class MaterialAndPackagingController(IMaterialAndPackagingService materialAndPackagingService) : ControllerBase
{
    private readonly IMaterialAndPackagingService _materialAndPackagingService = materialAndPackagingService;

    [HttpGet("material/import")]
    public async Task<IActionResult> GetMaterialImports([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetMaterialImportsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPut("material/import/create")]
    public async Task<IActionResult> CreateMaterialImports(List<MaterialImportRequest> request, [FromQuery] MaterialImportReason importReason, [FromQuery] int? originId)
    {
        var list = await _materialAndPackagingService.CreateMaterialImportsAsync(request, importReason, originId);
        if (list is null)
            return BadRequest("Cannot create import (check inputs).");
        return Ok(list);
    }

    [HttpGet("material/export")]
    public async Task<IActionResult> GetMaterialExports([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetMaterialExportsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpGet("material/export/create")]
    public async Task<IActionResult> CreateMaterialExports([FromQuery] int batchId, [FromQuery] int productId)
    {
        var list = await _materialAndPackagingService.CreateMaterialExportsAsync(batchId, productId);
        if (list is null)
            return BadRequest("Cannot create export (check inputs).");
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

    [HttpGet("material")]
    public async Task<IActionResult> GetMaterials([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetMaterialsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPut("material")]
    public async Task<IActionResult> CreateMaterial(MaterialRequest request)
    {
        var response = await _materialAndPackagingService.CreateMaterialAsync(request);
        if (response is null)
            return BadRequest("Cannot create material, check input.");
        return Ok(response);
    }

    [HttpPost("material/{materialId:int}")]
    public async Task<IActionResult> UpdateMaterial(int materialId, MaterialRequest request)
    {
        var response = await _materialAndPackagingService.UpdateMaterialAsync(materialId, request);
        if (response is null)
            return BadRequest("Material does not exist.");
        return Ok(response);
    }

    [HttpDelete("material/{materialId:int}")]
    public async Task<IActionResult> DeleteMaterial(int materialId)
    {
        var response = await _materialAndPackagingService.RemoveMaterialAsync(materialId);
        if (!response)
            return BadRequest("Material does not exist.");
        return Ok();
    }


    [HttpGet("packaging/import")]
    public async Task<IActionResult> GetPackagingImports([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetPackagingImportsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPut("packaging/import/create")]
    public async Task<IActionResult> CreatePackagingImports(List<PackagingImportRequest> request, [FromQuery] PackagingImportReason importReason, [FromQuery] int? originId)
    {
        var list = await _materialAndPackagingService.CreatePackagingImportsAsync(request, importReason, originId);
        if (list is null)
            return BadRequest("Cannot create import (check inputs).");
        return Ok(list);
    }

    [HttpGet("packaging/export")]
    public async Task<IActionResult> GetPackagingExports([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetPackagingExportsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpGet("packaging/export/create")]
    public async Task<IActionResult> CreatePackagingExports([FromQuery] int batchId, [FromQuery] int productId)
    {
        var list = await _materialAndPackagingService.CreatePackagingExportsAsync(batchId, productId);
        if (list is null)
            return BadRequest("Cannot create export (check inputs).");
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

    [HttpGet("packaging")]
    public async Task<IActionResult> GetPackagings([FromQuery] PagingRequest pageInfo)
    {
        var list = await _materialAndPackagingService.GetPackagingMaterialPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPut("packaging")]
    public async Task<IActionResult> CreatePackaging(PackagingMaterialRequest request)
    {
        var response = await _materialAndPackagingService.CreatePackagingMaterialAsync(request);
        if (response is null)
            return BadRequest("Cannot create packaging, check input.");
        return Ok(response);
    }

    [HttpPost("packaging/{packagingId:int}")]
    public async Task<IActionResult> UpdatePackaging(int packagingId, PackagingMaterialRequest request)
    {
        var response = await _materialAndPackagingService.UpdatePackagingMaterialAsync(packagingId, request);
        if (response is null)
            return BadRequest("Packaging does not exist.");
        return Ok(response);
    }

    [HttpDelete("packaging/{packagingId:int}")]
    public async Task<IActionResult> DeletePackaging(int packagingId)
    {
        var response = await _materialAndPackagingService.RemovePackagingMaterialAsync(packagingId);
        if (!response)
            return BadRequest("Packaging does not exist.");
        return Ok();
    }
}