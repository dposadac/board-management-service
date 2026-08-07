namespace Kanban.Application.DTOs;

/// <summary>
/// Resultado posible de ejecutar <see cref="UseCases.CreateTaskUseCase"/>.
/// </summary>
public enum CreateTaskOutcome
{
    /// <summary>Tarea creada exitosamente (201).</summary>
    Created,

    /// <summary>Idempotency-Key ya usada con el mismo cuerpo: se repite la respuesta original (201).</summary>
    Replayed,

    /// <summary>Idempotency-Key ya usada con un cuerpo distinto (409).</summary>
    Conflict,

    /// <summary>El usuario autenticado no es miembro del proyecto de la columna indicada (403).</summary>
    Forbidden,
}
