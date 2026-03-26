namespace Backend.Models;

public class MaterialExportRequest
{
    public int MaterialId { get; set; }
    public int BatchId { get; set; }
    public int Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}