using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using WeChooz.TechAssessment.Application.Services;

namespace WeChooz.TechAssessment.Infrastructure.Services;

public class CacheInvalidationService(IConnectionMultiplexer redis, IDistributedCache distributedCache) : ICacheInvalidationService
{
    public async Task InvalidateSessionCacheAsync(CancellationToken cancellationToken = default)
    {
        await InvalidateCacheByPatternAsync("sessions:*", cancellationToken);
        await InvalidateCacheByPatternAsync("participants:*", cancellationToken);
    }

    public async Task InvalidateParticipantCacheAsync(CancellationToken cancellationToken = default)
    {
        await InvalidateCacheByPatternAsync("participants:*", cancellationToken);
        await InvalidateCacheByPatternAsync("sessions:*", cancellationToken);
    }

    public async Task InvalidateCourseCacheAsync(CancellationToken cancellationToken = default)
    {
        await InvalidateCacheByPatternAsync("courses:*", cancellationToken);
        await InvalidateCacheByPatternAsync("sessions:*", cancellationToken);
    }

    public async Task InvalidateCacheByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        try
        {
            var server = redis.GetServer(redis.GetEndPoints().First());
            var keys = server.Keys(pattern: pattern);
            var database = redis.GetDatabase();
            var tasks = keys.Select(key => database.KeyDeleteAsync(key)).ToArray();

            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CACHE INVALIDATION ERROR: {ex.Message}");
        }
    }

    public async Task InvalidateCacheKeyAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await distributedCache.RemoveAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CACHE INVALIDATION ERROR: {ex.Message}");
        }
    }
}