namespace Backend.Models;

public class MaterialImportRequest
{
    public int MaterialId { get; set; }
    public int? OriginId { get; set; }
    public decimal Quantity { get; set; }
    public decimal ImportCost { get; set; }
    public DateOnly ImportDate { get; set; }
    public string Status { get; set; } = "";
}