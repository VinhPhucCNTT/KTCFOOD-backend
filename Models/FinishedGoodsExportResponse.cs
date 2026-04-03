using Backend.Entities;

namespace Backend.Models;

public class FinishedGoodsExportResponse(FinishedGoodsExport goodsExport)
{
    public int Id { get; set; } = goodsExport.Id;
    public int SalesOrderId { get; set; } = goodsExport.SalesOrderId;
    public int ProductId { get; set; } = goodsExport.ProductId;
    public int Quantity { get; set; } = goodsExport.Quantity;
    public DateOnly ExportDate { get; set; } = goodsExport.ExportDate;
}