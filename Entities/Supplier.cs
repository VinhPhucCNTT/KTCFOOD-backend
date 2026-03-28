namespace Backend.Entities;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }

    public ICollection<MaterialImport> MaterialImports { get; } = [];
    public ICollection<PackagingImport> PackagingImports { get; } = [];
}