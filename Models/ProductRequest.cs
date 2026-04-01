namespace Backend.Models;

public class ProductRequest
{
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal StandardPrice { get; set; }
    public int PreservationDurationInDays { get; set; }
}