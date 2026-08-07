using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementación de ITareaRepository usando EF Core.
/// Proporciona operaciones CRUD para tareas contra la tabla 'tareas' en PostgreSQL.
/// </summary>
public class TareaRepository : ITareaRepository
{
    private readonly KanbanDbContext _dbContext;

    public TareaRepository(KanbanDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ColumnTask> CreateAsync(ColumnTask task)
    {
        _dbContext.Tasks.Add(task);
        return await Task.FromResult(task);
    }

    public IQueryable<ColumnTask> Query()
    {
        return _dbContext.Tasks.AsQueryable();
    }

    public async Task<ColumnTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _dbContext.Tasks
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<ColumnTask?> UpdateAsync(ColumnTask task)
    {
        _dbContext.Tasks.Update(task);
        return await Task.FromResult(task);
    }

    public async Task<bool> DeleteAsync(Guid taskId)
    {
        var task = await _dbContext.Tasks.FindAsync(taskId);
        if (task == null)
        {
            return false;
        }

        _dbContext.Tasks.Remove(task);
        return true;
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public async Task<int> CountByColumnAsync(Guid columnId, CancellationToken cancellationToken)
    {
        return await _dbContext.Tasks
            .CountAsync(t => t.ColumnId == columnId, cancellationToken);
    }
}
