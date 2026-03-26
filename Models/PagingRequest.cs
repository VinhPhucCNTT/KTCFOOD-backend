namespace Backend.Models;

public class PagingRequest
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    PagingRequest(QueryRequest queryInfo)
    {
        PageIndex = queryInfo.PageIndex;
        PageSize = queryInfo.PageSize;
    }
}