using Microsoft.EntityFrameworkCore;

namespace Backend.Entities;

public class PackagingMaterial
{
    public int Id { get; set; }
    public string PackageName { get; set; } = "";
    public string CorrespondingUnit { get; set; } = "";
    public decimal StockQuantity { get; set; }

    public ICollection<PackagingImport> PackagingImports { get; } = [];
    public ICollection<PackagingExport> PackagingExports { get; } = [];
}