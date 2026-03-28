namespace Backend.Models;

public class BOMRequest
{
    public bool IsMaterial { get; set; } = false;
    public int OriginId { get; set; }
    public decimal QuantityPerUnit { get; set; }
}