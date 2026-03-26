namespace Backend.Models;

public class MaterialDto
{
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Type { get; set; } = "";
    public string Note { get; set; } = "";
    public decimal AvgPrice { get; set; }
}