using AppName.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AppName.Infrastructure.Services;

internal sealed class MemoryCacheInvalidator(
    IMemoryCache cache,
    ILogger<MemoryCacheInvalidator> logger) : ICacheInvalidator
{
    public void Invalidate(string key)
    {
        cache.Remove(key);
        logger.LogDebug("Cache invalidated for key: {CacheKey}", key);
    }

    public void InvalidateAll()
    {
        if (cache is MemoryCache mc)
        {
            mc.Clear();
            logger.LogDebug("Cache cleared (all entries invalidated)");
        }
    }
}
