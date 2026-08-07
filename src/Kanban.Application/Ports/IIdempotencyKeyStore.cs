namespace Kanban.Application.Ports;

/// <summary>
/// Puerto para almacenamiento de Idempotency-Key en caché.
/// Implementado en Infrastructure con IMemoryCache, usado en Api Controllers.
/// </summary>
public interface IIdempotencyKeyStore
{
    /// <summary>
    /// Obtiene la respuesta cacheada para una Idempotency-Key.
    /// </summary>
    /// <param name="resource">Recurso (ej. "tasks", "projects").</param>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <returns>Respuesta cacheada, o null si no existe o expiró.</returns>
    Task<IdempotencyResponse?> GetAsync(string resource, string idempotencyKey);

    /// <summary>
    /// Almacena una respuesta en caché para una Idempotency-Key (24h TTL).
    /// </summary>
    /// <param name="resource">Recurso (ej. "tasks", "projects").</param>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <param name="response">Respuesta a cachear.</param>
    /// <returns>Tarea que completa cuando la respuesta se ha almacenado.</returns>
    Task SetAsync(string resource, string idempotencyKey, IdempotencyResponse response);

    /// <summary>
    /// Verifica si existe una Idempotency-Key en caché.
    /// </summary>
    /// <param name="resource">Recurso (ej. "tasks", "projects").</param>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <returns><c>true</c> si existe una entrada en caché para esa clave.</returns>
    Task<bool> ExistsAsync(string resource, string idempotencyKey);
}
