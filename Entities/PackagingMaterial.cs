namespace Backend.Entities;

public class PackagingMaterial
{
    public int Id { get; set; }
    public string PackageName { get; set; } = "";
    public string Unit { get; set; } = "";
    public int StockQuantity { get; set; }

    public ICollection<PackagingImport> PackagingImports { get; } = [];
    public ICollection<PackagingExport> PackagingExports { get; } = [];
}