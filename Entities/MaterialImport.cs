namespace Backend.Entities;

public class MaterialImport
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public string Supplier { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateOnly ImportDate { get; set; }
    public string Status { get; set; } = "";
}