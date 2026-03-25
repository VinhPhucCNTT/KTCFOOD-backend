namespace Backend.Entities;

public class MaterialImport
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;
    public int SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal ImportCost { get; set; }
    public DateOnly ImportDate { get; set; }
    public string Status { get; set; } = "";
}