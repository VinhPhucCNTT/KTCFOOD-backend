namespace Backend.Models;

public class PackagingImportRequest
{
    public int PackagingMaterialId { get; set; }
    public int? OriginId { get; set; }
    public int Quantity { get; set; }
    public DateOnly ImportDate { get; set; }
}