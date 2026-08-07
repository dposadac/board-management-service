using Kanban.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementacion de <see cref="IPrioridadRepository"/> sobre EF Core.
/// </summary>
public sealed class PrioridadRepository : IPrioridadRepository
{
    private readonly KanbanDbContext _dbContext;

    public PrioridadRepository(KanbanDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Priorities.AnyAsync(p => p.Id == id, cancellationToken);
}
