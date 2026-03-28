namespace Backend.Models;

using Microsoft.EntityFrameworkCore;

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
            PageSize = pageSize,
            TotalItems = count,
            RemainingItems = count - (items.Count + (pageIndex - 1) * pageSize)
        };

        Items.AddRange(items);
    }


    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, PagingRequest pageInfo)
    {
        var count = await source.CountAsync();
        var items = await source.Skip((pageInfo.PageIndex - 1) * pageInfo.PageSize).Take(pageInfo.PageSize).ToListAsync();
        return new PaginatedList<T>(items, count, pageInfo.PageIndex, pageInfo.PageSize);
    }

    public static async Task<PaginatedList<TResult>> CreateAsync<TSource, TResult>(IQueryable<TSource> source, PagingRequest pageInfo, System.Linq.Expressions.Expression<Func<TSource, TResult>> selector)
    {
        var count = await source.CountAsync();
        var items = await source.Skip((pageInfo.PageIndex - 1) * pageInfo.PageSize).Take(pageInfo.PageSize).Select(selector).ToListAsync();
        return new PaginatedList<TResult>(items, count, pageInfo.PageIndex, pageInfo.PageSize);
    }
}

public class Metadata
{
    public int PageIndex { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int RemainingItems { get; set; }
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;
}