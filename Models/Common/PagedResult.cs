namespace StarterPackAPIV2.Models.Common;

/// <summary>
/// Represents a paged result from repository operations.
/// This is used internally by repositories and services.
/// </summary>
/// <typeparam name="T">The type of entity in the result</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// The list of items for the current page
    /// </summary>
    public List<T> Items { get; set; } = new();

    /// <summary>
    /// Total number of records in the database (across all pages)
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Total number of pages based on page size
    /// </summary>
    public int TotalPages { get; set; }

    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Whether there is a previous page
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Whether there is a next page
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>
    /// Creates a new paged result
    /// </summary>
    public PagedResult(List<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 0;
    }

    /// <summary>
    /// Parameterless constructor for serialization
    /// </summary>
    public PagedResult()
    {
    }
}
