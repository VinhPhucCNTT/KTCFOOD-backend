namespace Backend.Entities;

public class PackagingImport
{
    public int Id { get; set; }
    public int PackageId { get; set; }
    public PackagingMaterial PackagingMaterial { get; set; } = null!;
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public decimal Quantity { get; set; }
    public DateOnly ImportDate { get; set; }
}