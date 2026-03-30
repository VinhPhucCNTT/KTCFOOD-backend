namespace Backend.Models;

using Backend.Entities;

public class BOMResponse(BOM bom)
{
    public int Id { get; set; } = bom.Id;
    public int ProductId { get; set; } = bom.ProductId;
    public bool IsMaterial { get; set; } = bom.IsMaterial;
    public int? MaterialId { get; set; } = bom.MaterialId;
    public int? PackagingMaterialId { get; set; } = bom.PackagingMaterialId;
    public decimal QuantityPerUnit { get; set; } = bom.QuantityPerUnit;
}