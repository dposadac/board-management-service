using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace Kanban.Infrastructure.Persistence.Repositories;

public class ProyectoRepository : IProyectoRepository
{
    private readonly KanbanDbContext _context;

    public ProyectoRepository(KanbanDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        try
        {
            return await _context.Set<Project>()
               .AnyAsync(p => p.Id == projectId, cancellationToken);
        }
        catch (Exception ex)
        {
            Console.Write(ex.Message);
            throw;
        }
    }
}
