namespace Kanban.Domain.Ports;

/// <summary>
/// Puerto para validar que un usuario tiene acceso a un proyecto.
/// Implementado en Infrastructure, usado en Application casos de uso.
/// </summary>
public interface IProjectMembershipValidator
{
    /// <summary>
    /// Valida si un usuario es miembro del proyecto especificado.
    /// </summary>
    /// <param name="userId">Identificador del usuario autenticado.</param>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <returns>true si el usuario es miembro; false en caso contrario.</returns>
    Task<bool> CanUserAccessProjectAsync(Guid userId, Guid projectId);

    /// <summary>
    /// Obtiene los identificadores de todos los proyectos de los que el usuario es miembro.
    /// </summary>
    /// <param name="userId">Identificador del usuario autenticado.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Los identificadores de proyecto accesibles para ese usuario.</returns>
    Task<IReadOnlyCollection<Guid>> GetAccessibleProjectIdsAsync(Guid userId, CancellationToken cancellationToken);
}
