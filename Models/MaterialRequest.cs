namespace Backend.Models;

public class MaterialRequest
{
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal Quantity { get; set; }
    public string Type { get; set; } = "";
    public string Note { get; set; } = "";
    public decimal AvgPrice { get; set; }
}