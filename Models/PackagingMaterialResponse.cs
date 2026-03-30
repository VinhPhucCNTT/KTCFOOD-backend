using Backend.Entities;

namespace Backend.Models;

public class PackagingMaterialResponse(PackagingMaterial packagingMaterial)
{
    public int Id { get; set; } = packagingMaterial.Id;
    public string PackageName { get; set; } = packagingMaterial.PackageName;
    public string Unit { get; set; } = packagingMaterial.Unit;
}