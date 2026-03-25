namespace Backend.Models;

public class LaborDto
{
    public int WorkerCount { get; set; }
    public DateOnly WorkDate { get; set; }
    public string Note { get; set; } = "";
}