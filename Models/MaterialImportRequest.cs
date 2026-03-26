namespace Backend.Models;

public class MaterialImportRequest
{
    public int MaterialId { get; set; }
    public int SupplierId { get; set; }
    public int Quantity { get; set; }
    public decimal ImportCost { get; set; }
    public DateOnly ImportDate { get; set; }
    public string Status { get; set; } = "";
}