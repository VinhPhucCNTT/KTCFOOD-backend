namespace Backend.Models;

using System.Reflection;
using System.Linq.Expressions;
using Backend.Entities;
using Microsoft.EntityFrameworkCore;

public class QuerySpecification<T>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
    public string SortOrder { get; set; } = "asc";
    public Expression<Func<T, bool>>? Filter { get; set; }

    // For complex filters with multiple criteria
    public List<Expression<Func<T, bool>>> Filters { get; set; } = [];
}

public class QueryMetadata(int itemsCount)
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
    public int RemainingItems => TotalItems - (itemsCount + (PageIndex - 1) * PageSize);
}

// Enhanced PaginatedList
public class QueryResponse<T>
{
    public List<T> Items { get; set; } = null!;
    public QueryMetadata Meta { get; set; } = null!;

    public static async Task<QueryResponse<T>> CreateAsync(
        IQueryable<T> query,
        PagingRequest spec)
    {
        var count = await query.CountAsync();
        var items = await query.Skip((spec.PageIndex - 1) * spec.PageSize)
                               .Take(spec.PageSize)
                               .ToListAsync();

        return new QueryResponse<T>
        {
            Items = items,
            Meta = new QueryMetadata(items.Count)
            {
                PageIndex = spec.PageIndex,
                PageSize = spec.PageSize,
                TotalItems = count
            }
        };
    }

    public static async Task<QueryResponse<TResult>> CreateAsync<TSource, TResult>(
        IQueryable<TSource> query,
        PagingRequest spec,
        Expression<Func<TSource, TResult>> select)
    {
        var count = await query.CountAsync();
        var items = await query.Skip((spec.PageIndex - 1) * spec.PageSize)
                               .Take(spec.PageSize)
                               .Select(select)
                               .ToListAsync();

        return new QueryResponse<TResult>
        {
            Items = items,
            Meta = new QueryMetadata(items.Count)
            {
                PageIndex = spec.PageIndex,
                PageSize = spec.PageSize,
                TotalItems = count
            }
        };
    }

    public static async Task<QueryResponse<T>> CreateAsync(
        IQueryable<T> query,
        QuerySpecification<T> spec)
    {
        // Apply all filters
        if (spec.Filter != null)
            query = query.Where(spec.Filter);

        foreach (var filter in spec.Filters)
            query = query.Where(filter);

        // Apply sorting
        if (!string.IsNullOrEmpty(spec.SortBy))
            query = ApplySorting(query, spec.SortBy, spec.SortOrder);

        var count = await query.AsAsyncEnumerable().CountAsync();
        var items = await query.Skip((spec.PageIndex - 1) * spec.PageSize)
                               .Take(spec.PageSize)
                               .ToListAsync();

        return new QueryResponse<T>
        {
            Items = items,
            Meta = new QueryMetadata(items.Count)
            {
                PageIndex = spec.PageIndex,
                PageSize = spec.PageSize,
                TotalItems = count
            }
        };
    }

    public static async Task<QueryResponse<TResult>> CreateAsync<TSource, TResult>(
        IQueryable<TSource> query,
        QuerySpecification<TSource> spec,
        Expression<Func<TSource, TResult>> select)
    {
        // Apply all filters
        if (spec.Filter != null)
            query = query.Where(spec.Filter);

        if (spec.Filters is not null)
            foreach (var filter in spec.Filters)
                query = query.Where(filter);

        // Apply sorting
        if (!string.IsNullOrEmpty(spec.SortBy))
            query = ApplySorting(query, spec.SortBy, spec.SortOrder);

        var count = await query.AsAsyncEnumerable().CountAsync();
        var items = await query.Skip((spec.PageIndex - 1) * spec.PageSize)
                               .Take(spec.PageSize)
                               .Select(select)
                               .ToListAsync();

        return new QueryResponse<TResult>
        {
            Items = items,
            Meta = new QueryMetadata(items.Count)
            {
                PageIndex = spec.PageIndex,
                PageSize = spec.PageSize,
                TotalItems = count
            }
        };
    }

    private static IQueryable<TT> ApplySorting<TT>(
        IQueryable<TT> query,
        string sortBy,
        string sortOrder)
    {
        var parameter = Expression.Parameter(typeof(TT), "x");
        var property = Expression.Property(parameter, sortBy);
        var lambda = Expression.Lambda(property, parameter);

        string methodName = sortOrder.ToLower() == "desc"
            ? "OrderByDescending"
            : "OrderBy";

        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            [typeof(TT), property.Type],
            query.Expression,
            Expression.Quote(lambda));

        return query.Provider.CreateQuery<TT>(resultExpression);
    }
}