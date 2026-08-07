using Kanban.Domain.Entities;

namespace Kanban.Domain.Ports;

/// <summary>
/// Puerto para operaciones CRUD de tareas.
/// Implementado en Infrastructure, usado en Application casos de uso.
/// </summary>
public interface ITareaRepository
{
    /// <summary>
    /// Crea una nueva tarea en la base de datos.
    /// </summary>
    /// <param name="task">Tarea a crear.</param>
    /// <returns>La tarea creada.</returns>
    Task<ColumnTask> CreateAsync(ColumnTask task);

    /// <summary>
    /// Obtiene tareas con filtrado y paginación opcionales.
    /// Retorna IQueryable para permitir filtrado en servidor.
    /// </summary>
    /// <returns>Consulta sobre todas las tareas, sin materializar.</returns>
    IQueryable<ColumnTask> Query();

    /// <summary>
    /// Busca una tarea por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la tarea.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>La tarea, o <c>null</c> si no existe.</returns>
    Task<ColumnTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una tarea existente.
    /// </summary>
    /// <param name="task">Tarea con los valores actualizados.</param>
    /// <returns>La tarea actualizada, o <c>null</c> si no existia.</returns>
    Task<ColumnTask?> UpdateAsync(ColumnTask task);

    /// <summary>
    /// Elimina una tarea por su identificador.
    /// </summary>
    /// <param name="taskId">Identificador de la tarea a eliminar.</param>
    /// <returns><c>true</c> si la tarea existia y se elimino; <c>false</c> en caso contrario.</returns>
    Task<bool> DeleteAsync(Guid taskId);

    /// <summary>
    /// Guarda los cambios en la base de datos.
    /// </summary>
    /// <returns>Tarea que completa cuando los cambios se han persistido.</returns>
    Task SaveChangesAsync();

    /// <summary>
    /// Cuenta el número de tareas asociadas a una columna específica.
    /// Utilizado para validar si una columna puede ser eliminada.
    /// </summary>
    /// <param name="columnId">Identificador de la columna.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Número de tareas en la columna.</returns>
    Task<int> CountByColumnAsync(Guid columnId, CancellationToken cancellationToken);
}
