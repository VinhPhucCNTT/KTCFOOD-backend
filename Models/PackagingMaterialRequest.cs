namespace Backend.Models;

public class PackagingMaterialRequest
{
    public string PackageName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal StockQuantity { get; set; }
}