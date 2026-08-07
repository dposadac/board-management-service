namespace Kanban.Domain.Ports;

/// <summary>
/// Puerto de solo lectura para verificar la existencia de una prioridad.
/// Implementado en Infrastructure, usado por los Validators de Application.
/// </summary>
public interface IPrioridadRepository
{
    /// <summary>
    /// Verifica si existe una prioridad con el identificador dado.
    /// </summary>
    /// <param name="id">Identificador de la prioridad.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns><c>true</c> si existe una fila con ese identificador.</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
}
