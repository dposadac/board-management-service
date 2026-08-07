namespace Kanban.Application.Ports;

/// <summary>
/// Respuesta cacheada para replicación en reintentos idempotentes.
/// </summary>
public class IdempotencyResponse
{
    /// <summary>Gets or sets el codigo HTTP de la respuesta original.</summary>
    public int StatusCode { get; set; }

    /// <summary>Gets or sets el content-type de la respuesta original.</summary>
    public string ContentType { get; set; } = "application/json";

    /// <summary>Gets or sets el cuerpo JSON completo de la respuesta original.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets la huella (hash SHA-256) del cuerpo de la peticion original que genero
    /// esta respuesta. Permite distinguir un reintento identico (mismo cuerpo) de una
    /// reutilizacion de la misma Idempotency-Key con datos distintos (FR-008 vs FR-009).
    /// </summary>
    public string RequestFingerprint { get; set; } = string.Empty;

    /// <summary>Gets or sets el momento en que se almaceno la respuesta.</summary>
    public DateTime CachedAt { get; set; }

    /// <summary>Gets or sets el momento en que expira la entrada cacheada.</summary>
    public DateTime ExpiresAt { get; set; }
}
