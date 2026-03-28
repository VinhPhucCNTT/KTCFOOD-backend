using Backend.Entities;

namespace Backend.Models;

public class MaterialResponse(Material material)
{
    public int Id { get; set; } = material.Id;
    public string Name { get; set; } = material.Name;
    public string Unit { get; set; } = material.Unit;
    public string Type { get; set; } = material.Type;
    public string Note { get; set; } = material.Note;
    public decimal AvgPrice { get; set; } = material.AvgPrice;
}