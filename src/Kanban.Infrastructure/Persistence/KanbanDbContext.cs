using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence;

/// <summary>
/// Contexto de EF Core de FlowBoard.
/// </summary>
public sealed class KanbanDbContext : DbContext
{
    /// <summary>
    /// Inicializa una nueva instancia de <see cref="KanbanDbContext"/>.
    /// </summary>
    /// <param name="options">Opciones del contexto.</param>
    public KanbanDbContext(DbContextOptions<KanbanDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets el conjunto de usuarios.</summary>
    public DbSet<User> Users => Set<User>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KanbanDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
