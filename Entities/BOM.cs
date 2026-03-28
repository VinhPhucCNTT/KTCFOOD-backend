using Microsoft.EntityFrameworkCore.Storage;

namespace Backend.Entities;

public class BOM // a.k.a. Bill of Materials
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public bool IsMaterial { get; set; } = false;
    public int? MaterialId { get; set; }
    public Material? Material { get; set; } = null!;
    public int? PackagingMaterialId { get; set; }
    public PackagingMaterial? PackagingMaterial { get; set; }
    public decimal QuantityPerUnit { get; set; }
}