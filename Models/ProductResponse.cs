using Backend.Entities;

namespace Backend.Models;

public class ProductResponse(Product product)
{
    public int Id { get; set; } = product.Id;
    public string ProductCode { get; set; } = product.ProductCode;
    public string ProductName { get; set; } = product.ProductName;
    public string Unit { get; set; } = product.Unit;
    public decimal StandardPrice { get; set; } = product.StandardPrice;
    public int PreservationDurationInDays { get; set; } = product.PreservationDurationInDays;
    public DateTime CreatedAt { get; set; } = product.CreatedAt;
}