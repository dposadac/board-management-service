using Kanban.Application.Ports;
using Microsoft.Extensions.Caching.Memory;

namespace Kanban.Infrastructure.Idempotency;

/// <summary>
/// Implementación de IIdempotencyKeyStore usando IMemoryCache de ASP.NET Core.
/// TTL: 24 horas. Clave: "{resource}:{idempotency-key}" para evitar colisiones.
/// </summary>
public class IdempotencyKeyStore : IIdempotencyKeyStore
{
    private const int CacheTtlHours = 24;

    private readonly IMemoryCache _cache;

    public IdempotencyKeyStore(IMemoryCache cache)
    {
        _cache = cache;
    }

    public async Task<IdempotencyResponse?> GetAsync(string resource, string idempotencyKey)
    {
        var cacheKey = BuildCacheKey(resource, idempotencyKey);
        return await Task.FromResult(_cache.TryGetValue(cacheKey, out IdempotencyResponse? response) ? response : null);
    }

    public async Task SetAsync(string resource, string idempotencyKey, IdempotencyResponse response)
    {
        var cacheKey = BuildCacheKey(resource, idempotencyKey);
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(CacheTtlHours),
        };
        _cache.Set(cacheKey, response, cacheOptions);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(string resource, string idempotencyKey)
    {
        var cacheKey = BuildCacheKey(resource, idempotencyKey);
        return await Task.FromResult(_cache.TryGetValue(cacheKey, out _));
    }

    private static string BuildCacheKey(string resource, string idempotencyKey)
    {
        return $"idempotency:{resource}:{idempotencyKey}";
    }
}
