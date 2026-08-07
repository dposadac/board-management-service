using Kanban.Domain.Ports;
using Kanban.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.ProjectMembership;

/// <summary>
/// Implementación de IProjectMembershipValidator.
/// Consulta la tabla usuarios_proyectos (UserProject) para validar membresía de proyecto.
/// </summary>
public class ProjectMembershipValidator : IProjectMembershipValidator
{
    private readonly KanbanDbContext _dbContext;

    public ProjectMembershipValidator(KanbanDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Verifica si el usuario especificado es miembro del proyecto.
    /// </summary>
    /// <param name="userId">Identificador del usuario.</param>
    /// <param name="projectId">Identificador del proyecto.</param>
    /// <returns><c>true</c> si el usuario es miembro del proyecto.</returns>
    public async Task<bool> CanUserAccessProjectAsync(Guid userId, Guid projectId)
    {
        return await _dbContext.UserProjects
            .AnyAsync(up => up.UserId == userId && up.ProjectId == projectId);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<Guid>> GetAccessibleProjectIdsAsync(
        Guid userId, CancellationToken cancellationToken)
    {
        return await _dbContext.UserProjects
            .Where(up => up.UserId == userId)
            .Select(up => up.ProjectId)
            .ToListAsync(cancellationToken);
    }
}
