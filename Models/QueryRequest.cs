namespace Backend.Models;

public class QueryRequest : PagingRequest
{
    public string FilterBy { get; set; } = "";
    public string SortBy { get; set; } = "";
    public bool SortAsc { get; set; }
}