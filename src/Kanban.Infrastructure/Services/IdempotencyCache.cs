using Microsoft.Extensions.Caching.Memory;

namespace Kanban.Infrastructure.Services;

/// <summary>
/// Servicio de caché de idempotencia para evitar duplicación de operaciones.
/// Almacena respuestas en memoria con TTL de 24 horas.
/// </summary>
public class IdempotencyCache
{
    private const int TtlHours = 24;
    private const string KeyPrefix = "columns:idempotency:";
    private readonly IMemoryCache _cache;

    public IdempotencyCache(IMemoryCache cache)
    {
        _cache = cache;
    }

    /// <summary>
    /// Intenta obtener una respuesta cacheada para la Idempotency-Key dada.
    /// </summary>
    /// <typeparam name="T">Tipo de la respuesta cacheada.</typeparam>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <returns>Valor cacheado o null si no se encontró.</returns>
    public T? TryGet<T>(string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return default;
        }

        var key = $"{KeyPrefix}{idempotencyKey}";
        if (_cache.TryGetValue(key, out var cached))
        {
            return (T?)cached;
        }

        return default;
    }

    /// <summary>
    /// Almacena una respuesta en caché para la Idempotency-Key dada, con TTL de 24 horas.
    /// </summary>
    /// <typeparam name="T">Tipo de la respuesta a almacenar.</typeparam>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <param name="value">Respuesta a almacenar.</param>
    public void Set<T>(string idempotencyKey, T value)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return;
        }

        var key = $"{KeyPrefix}{idempotencyKey}";
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(TtlHours),
        };

        _cache.Set(key, value, cacheOptions);
    }

    /// <summary>
    /// Obtiene el cuerpo de la request original almacenado en la caché.
    /// Utilizado para detectar conflictos cuando se reutiliza una Idempotency-Key con datos diferentes.
    /// </summary>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <returns>Hash del cuerpo original, o null si no está cacheado.</returns>
    public string? GetRequestBodyHash(string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return null;
        }

        var key = $"{KeyPrefix}{idempotencyKey}:bodyhash";
        if (_cache.TryGetValue(key, out var hash))
        {
            return (string?)hash;
        }

        return null;
    }

    /// <summary>
    /// Almacena el hash del cuerpo de la request original en caché.
    /// </summary>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <param name="bodyHash">Hash del cuerpo de la request.</param>
    public void SetRequestBodyHash(string idempotencyKey, string bodyHash)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            return;
        }

        var key = $"{KeyPrefix}{idempotencyKey}:bodyhash";
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(TtlHours),
        };

        _cache.Set(key, bodyHash, cacheOptions);
    }
}
