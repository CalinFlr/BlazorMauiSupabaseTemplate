using AppName.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace AppName.Application.Common.Behaviors;

/// <summary>
/// Caches query results for requests implementing ICacheableQuery.
/// Add ICacheableQuery to a query record to enable caching.
/// See ICacheableQuery.cs for usage example.
/// </summary>
public class CachingBehavior<TRequest, TResponse>(
    IMemoryCache cache,
    ILogger<CachingBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken ct)
    {
        if (request is not ICacheableQuery cacheable)
        {
            return await next();
        }

        var cacheKey = cacheable.CacheKey;

        if (cache.TryGetValue(cacheKey, out TResponse? cached) && cached is not null)
        {
            logger.LogDebug("Cache hit for {CacheKey}", cacheKey);
            return cached;
        }

        var response = await next();

        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = cacheable.Expiration ?? TimeSpan.FromMinutes(5)
        };

        cache.Set(cacheKey, response, options);
        logger.LogDebug("Cache set for {CacheKey}, expires in {Expiration}", cacheKey, options.AbsoluteExpirationRelativeToNow);

        return response;
    }
}
