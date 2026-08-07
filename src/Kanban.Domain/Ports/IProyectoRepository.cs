namespace Kanban.Domain.Ports;

/// <summary>
/// Puerto para validación de proyectos. Implementado en Infrastructure, usado por los
/// validadores de Application para verificar la existencia de un proyecto antes de crear/actualizar columnas.
/// </summary>
public interface IProyectoRepository
{
    /// <summary>
    /// Verifica si existe un proyecto con el identificador dado.
    /// </summary>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si existe el proyecto; <c>false</c> en caso contrario.</returns>
    Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken);
}
