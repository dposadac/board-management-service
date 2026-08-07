using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementacion de <see cref="IUserRepository"/> sobre EF Core.
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly KanbanDbContext _context;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="UserRepository"/>.
    /// </summary>
    /// <param name="context">Contexto de EF Core.</param>
    public UserRepository(KanbanDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public Task<User?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        _context.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        _context.Users.AnyAsync(user => user.Id == id, cancellationToken);
}
