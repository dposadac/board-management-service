using Kanban.Domain.Entities;

namespace Kanban.Domain.Ports;

/// <summary>
/// Puerto para operaciones CRUD de columnas. Implementado en Infrastructure, usado por los
/// casos de uso de columnas (crear, listar, actualizar, eliminar).
/// </summary>
public interface IColumnaRepository
{
    /// <summary>
    /// Verifica si existe una columna con el identificador dado.
    /// </summary>
    /// <param name="id">Identificador de la columna.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si existe una fila con ese identificador.</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Busca una columna por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la columna.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>La columna, o <c>null</c> si no existe.</returns>
    Task<Column?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene columnas con filtrado y paginación opcionales.
    /// </summary>
    /// <param name="nameFilter">Filtro de nombre (búsqueda parcial, case-insensitive), o null para no filtrar.</param>
    /// <param name="projectIdFilter">Filtro de projectId (exacto), o null para no filtrar.</param>
    /// <param name="page">Número de página (1-based).</param>
    /// <param name="pageSize">Tamaño de página (máximo 100).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Tupla (total count, columnas de esta página).</returns>
    Task<(int Total, List<Column> Columns)> ListAsync(
        string? nameFilter,
        Guid? projectIdFilter,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    /// <summary>
    /// Crea una nueva columna en la base de datos.
    /// </summary>
    /// <param name="column">Columna a crear.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>La columna creada.</returns>
    Task<Column> CreateAsync(Column column, CancellationToken cancellationToken);

    /// <summary>
    /// Actualiza una columna existente.
    /// </summary>
    /// <param name="column">Columna con los valores actualizados.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>La columna actualizada, o <c>null</c> si no existía.</returns>
    Task<Column?> UpdateAsync(Column column, CancellationToken cancellationToken);

    /// <summary>
    /// Elimina una columna por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la columna a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si la columna existía y se eliminó; <c>false</c> en caso contrario.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Guarda los cambios en la base de datos.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Tarea que completa cuando los cambios se han persistido.</returns>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
