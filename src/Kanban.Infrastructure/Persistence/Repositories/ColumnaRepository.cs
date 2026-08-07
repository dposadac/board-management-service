using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

/// <summary>
/// Implementacion de <see cref="IColumnaRepository"/> sobre EF Core.
/// </summary>
public sealed class ColumnaRepository : IColumnaRepository
{
    private readonly KanbanDbContext _dbContext;

    public ColumnaRepository(KanbanDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Columns.AnyAsync(c => c.Id == id, cancellationToken);

    public Task<Column?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Columns.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<(int Total, List<Column> Columns)> ListAsync(
        string? nameFilter,
        Guid? projectIdFilter,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Columns.AsQueryable();

        if (!string.IsNullOrWhiteSpace(nameFilter))
        {
            query = query.Where(c => EF.Functions.ILike(c.Name, $"%{nameFilter}%"));
        }

        if (projectIdFilter.HasValue && projectIdFilter.Value != Guid.Empty)
        {
            query = query.Where(c => c.ProjectId == projectIdFilter.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var skip = (page - 1) * pageSize;
        var columns = await query
            .Skip(skip)
            .Take(pageSize)
            .OrderBy(c => c.Order)
            .ToListAsync(cancellationToken);

        return (total, columns);
    }

    public async Task<Column> CreateAsync(Column column, CancellationToken cancellationToken)
    {
        _dbContext.Columns.Add(column);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
            throw;
        }

        return column;
    }

    public async Task<Column?> UpdateAsync(Column column, CancellationToken cancellationToken)
    {
        var existing = await GetByIdAsync(column.Id, cancellationToken);
        if (existing == null)
        {
            return null;
        }

        _dbContext.Entry(existing).CurrentValues.SetValues(column);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var column = await GetByIdAsync(id, cancellationToken);
        if (column == null)
        {
            return false;
        }

        _dbContext.Columns.Remove(column);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
