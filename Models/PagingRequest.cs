namespace Backend.Models;

public class PagingRequest
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? FilterBy { get; set; }
    public string? SortBy { get; set; }
    public bool? SortAsc { get; set; }
}