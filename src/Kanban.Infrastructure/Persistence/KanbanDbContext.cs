using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using DomainTask = Kanban.Domain.Entities.ColumnTask;

namespace Kanban.Infrastructure.Persistence;

public sealed class KanbanDbContext : DbContext
{
    public KanbanDbContext(DbContextOptions<KanbanDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Priority> Priorities => Set<Priority>();

    public DbSet<Status> Statuses => Set<Status>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Column> Columns => Set<Column>();

    public DbSet<DomainTask> Tasks => Set<DomainTask>();

    public DbSet<UserProject> UserProjects => Set<UserProject>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KanbanDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
