namespace Backend.Models;

using Backend.Entities;

public class FinishedGoodsExportRequest
{
    public int SalesOrderId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}