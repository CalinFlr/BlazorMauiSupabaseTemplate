using AppName.Application.Common.Behaviors;
using AppName.Application.Common.Interfaces;
using FluentAssertions;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AppName.Application.Tests;

// Test fixtures
internal record NonCacheableQuery : IRequest<string>;

internal record CacheableQuery(string Key) : IRequest<string>, ICacheableQuery
{
    public string CacheKey => $"test:{Key}";
    public TimeSpan? Expiration => TimeSpan.FromMinutes(1);
}

public class CachingBehaviorTests
{
    private readonly IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());

    [Fact]
    public async Task Should_Call_Next_When_Request_Is_Not_Cacheable()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<NonCacheableQuery, string>>>();
        var behavior = new CachingBehavior<NonCacheableQuery, string>(_cache, logger);
        var callCount = 0;
        RequestHandlerDelegate<string> next = (_) => { callCount++; return Task.FromResult("result"); };

        var result = await behavior.Handle(
            new NonCacheableQuery(), next, TestContext.Current.CancellationToken);

        result.Should().Be("result");
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task Should_Cache_Result_On_First_Call()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<CacheableQuery, string>>>();
        var behavior = new CachingBehavior<CacheableQuery, string>(_cache, logger);
        var callCount = 0;
        RequestHandlerDelegate<string> next = (_) => { callCount++; return Task.FromResult("first-call"); };

        var result = await behavior.Handle(
            new CacheableQuery("key1"), next, TestContext.Current.CancellationToken);

        result.Should().Be("first-call");
        callCount.Should().Be(1);

        // Verify it's in cache
        _cache.TryGetValue("test:key1", out string? cached).Should().BeTrue();
        cached.Should().Be("first-call");
    }

    [Fact]
    public async Task Should_Return_Cached_Result_On_Second_Call()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<CacheableQuery, string>>>();
        var behavior = new CachingBehavior<CacheableQuery, string>(_cache, logger);
        var callCount = 0;
        var responses = new[] { "first-call", "second-call" };
        RequestHandlerDelegate<string> next = (_) => Task.FromResult(responses[callCount++]);

        // First call — should go through
        await behavior.Handle(new CacheableQuery("key2"), next, TestContext.Current.CancellationToken);

        // Second call — should return cached
        var result = await behavior.Handle(
            new CacheableQuery("key2"), next, TestContext.Current.CancellationToken);

        result.Should().Be("first-call"); // Cached from first call
        callCount.Should().Be(1);          // Only called once
    }

    [Fact]
    public async Task Different_Keys_Should_Not_Share_Cache()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<CacheableQuery, string>>>();
        var behavior = new CachingBehavior<CacheableQuery, string>(_cache, logger);
        var responses = new[] { "result-a", "result-b" };
        var callCount = 0;
        RequestHandlerDelegate<string> next = (_) => Task.FromResult(responses[callCount++]);

        await behavior.Handle(new CacheableQuery("a"), next, TestContext.Current.CancellationToken);
        var resultB = await behavior.Handle(new CacheableQuery("b"), next, TestContext.Current.CancellationToken);

        resultB.Should().Be("result-b");
        callCount.Should().Be(2);
    }
}
