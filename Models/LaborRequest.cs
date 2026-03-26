namespace Backend.Models;

public class LaborRequest
{
    public int WorkerCount { get; set; }
    public DateOnly WorkDate { get; set; }
    public string Note { get; set; } = "";
}