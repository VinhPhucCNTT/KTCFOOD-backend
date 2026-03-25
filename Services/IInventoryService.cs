namespace Backend.Services;

using Backend.Models;
using Backend.Entities;

public interface IInventoryService
{
    Task<int?> GetProductInventoryCountAsync(int productId);
    Task<FinishedGoodsInventory?> ModifyGoodsInventoryAsync(int inventoryId, FinishedGoodsInventoryDto request);
    Task<bool> DeleteGoodsInventoryAsync(int inventoryId);
}