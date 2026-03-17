using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class PaginatedList<T>
{
    public List<T> Items { get; private set; } = [];
    public Metadata Meta { get; private set; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        Meta = new Metadata
        {
            PageIndex = pageIndex,
            TotalPages = (int)Math.Ceiling(count / (double)pageSize),
            PageSize = pageSize
        };

        Items.AddRange(items);
    }


    public static async Task<PaginatedList<T>?> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
    {
        var count = await source.CountAsync();
        var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
        return new PaginatedList<T>(items, count, pageIndex, pageSize);
    }
}

public class Metadata
{
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}