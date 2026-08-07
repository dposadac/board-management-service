namespace Kanban.Application.DTOs;

/// <summary>
/// Resultado posible de ejecutar <see cref="UseCases.UpdateTaskUseCase"/>.
/// </summary>
public enum UpdateTaskOutcome
{
    /// <summary>Tarea actualizada exitosamente (200).</summary>
    Updated,

    /// <summary>No existe ninguna tarea con el id indicado (404).</summary>
    NotFound,

    /// <summary>El usuario autenticado no es miembro del proyecto de la tarea (403).</summary>
    Forbidden,
}
