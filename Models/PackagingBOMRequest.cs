namespace Backend.Models;

public class PackagingBOMRequest
{
    public int PackagingMaterialId { get; set; }
    public decimal QuantityPerUnit { get; set; }
}