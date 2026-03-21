namespace Backend.Entities;

public class Shipment
{
    public Guid Id { get; set; }
    public string ProductType { get; set; } = "";
    public string WorkingShift { get; set; } = "";
    public DateOnly ManufactureDate { get; set; }
    public int WorkerCount { get; set; }

}