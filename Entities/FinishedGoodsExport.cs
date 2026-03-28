using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Entities;

public class FinishedGoodsExport
{
    public int Id { get; set; }
    public int SalesOrderId { get; set; }
    public SalesOrder SalesOrder { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public DateOnly ExportDate { get; set; }
}