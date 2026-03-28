namespace Backend.Models;

public class ProductQueryRequest
{
    // Paging
    const int maxPageSize = 50;
    private int _pageSize = 10;
    public int Page { get; set; } = 1;

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > maxPageSize) ? maxPageSize : value;
    }

    // Sorting
    public string SortBy { get; set; } = "Id";
    public string SortOrder { get; set; } = "asc";

    // Filtering
    public string? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SearchTerm { get; set; }
    public bool? IsActive { get; set; }

    // Helper property
    public int Skip => (Page - 1) * PageSize;
}