namespace Kanban.Application.DTOs;

/// <summary>
/// Resultado posible de ejecutar <see cref="UseCases.DeleteTaskUseCase"/>.
/// </summary>
public enum DeleteTaskOutcome
{
    /// <summary>Tarea eliminada exitosamente (204).</summary>
    Deleted,

    /// <summary>No existe ninguna tarea con el id indicado, o ya fue eliminada (404).</summary>
    NotFound,

    /// <summary>El usuario autenticado no es miembro del proyecto de la tarea (403).</summary>
    Forbidden,
}
