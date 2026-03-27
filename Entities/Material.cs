namespace Backend.Entities;

public class Material
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Type { get; set; } = "";
    public string Note { get; set; } = "";
    public decimal AvgPrice { get; set; }
    public decimal Amount { get; set; }

    public ICollection<BOM> BOMs { get; } = [];
    public ICollection<MaterialImport> MatImports { get; } = [];
    public ICollection<MaterialExport> MatExports { get; } = [];
}