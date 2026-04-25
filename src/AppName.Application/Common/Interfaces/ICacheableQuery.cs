namespace AppName.Application.Common.Interfaces;

/// <summary>
/// Implement on a query record to enable automatic result caching via CachingBehavior.
/// Pipeline: LoggingBehavior → ValidationBehavior → CachingBehavior (order matters).
/// </summary>
/// <example>
/// public record GetUserStoriesQuery(int Page, int PageSize)
///     : IRequest&lt;Result&lt;PagedResult&lt;GetUserStoriesResponse&gt;&gt;&gt;, ICacheableQuery
/// {
///     public string CacheKey => $"stories:user:p={Page}:ps={PageSize}";
///     public TimeSpan? Expiration => TimeSpan.FromMinutes(5);
/// }
/// </example>
public interface ICacheableQuery
{
    string CacheKey { get; }
    TimeSpan? Expiration => null;
}
