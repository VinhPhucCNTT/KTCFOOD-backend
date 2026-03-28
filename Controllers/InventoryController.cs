namespace Backend.Controllers;

using Backend.Services;
using Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

//[Authorize(Roles = "Inventory")]
[Route("api/inventory")]
[ApiController]
public class InventoryController(IInventoryService inventoryService) : ControllerBase
{
    private readonly IInventoryService _inventoryService = inventoryService;

    [HttpGet("product/{productId:int}/count")]
    public async Task<IActionResult> GetTotalInventoryCount(int productId)
    {
        var count = await _inventoryService.GetTotalProductInventoryCountAsync(productId);
        if (count is null)
            return BadRequest("Product does not exist in inventory.");
        return Ok(count);
    }

    [HttpGet("product")]
    public async Task<IActionResult> GetProductsPaginated([FromQuery] PagingRequest pageInfo)
    {
        var list = await _inventoryService.GetProductsPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPut("product")]
    public async Task<IActionResult> AddProduct(ProductRequest request)
    {
        var product = await _inventoryService.CreateProductAsync(request);
        if (product is null)
            return BadRequest("Product code already exists.");
        return Ok(product);
    }

    [HttpPost("product/{productId:int}")]
    public async Task<IActionResult> ModifyProduct(int productId, ProductRequest request)
    {
        var newProduct = await _inventoryService.ModifyProductAsync(productId, request);
        if (newProduct is null)
            return BadRequest("Product does not exist.");
        return Ok(newProduct);
    }

    [HttpDelete("product/{productId:int}")]
    public async Task<IActionResult> DeleteProduct(int productId)
    {
        var result = await _inventoryService.DeleteProductAsync(productId);
        if (!result)
            return BadRequest("Product does not exist.");
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetInventoryPaginated([FromQuery] PagingRequest pageInfo)
    {
        var list = await _inventoryService.GetInventoryPaginatedAsync(pageInfo);
        return Ok(list);
    }

    [HttpPost("{inventoryId:int}")]
    public async Task<IActionResult> UpdateInventory(int inventoryId, DateOnly preservationEndDate)
    {
        var newInventory = await _inventoryService.ModifyGoodsInventoryAsync(inventoryId, preservationEndDate);
        if (newInventory is null)
            return BadRequest("Inventory item does not exist.");
        return Ok(newInventory);
    }

    [HttpDelete("{inventoryId:int})")]
    public async Task<IActionResult> DeleteInventory(int inventoryId)
    {
        var result = await _inventoryService.DeleteGoodsInventoryAsync(inventoryId);
        if (!result)
            return BadRequest("Inventory item does not exist.");
        return Ok();
    }
}