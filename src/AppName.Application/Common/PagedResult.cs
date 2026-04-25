namespace AppName.Application.Common;

public record PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
    {
        if (Items is null)
        {
            throw new ArgumentNullException(nameof(Items));
        }

        if (TotalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(TotalCount), "TotalCount cannot be negative.");
        }

        if (Page <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Page), "Page must be greater than zero.");
        }

        if (PageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), "PageSize must be greater than zero.");
        }

        this.Items = Items;
        this.TotalCount = TotalCount;
        this.Page = Page;
        this.PageSize = PageSize;
    }

    public IReadOnlyList<T> Items { get; init; }
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }

    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
