using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

/// <summary>
/// Caso de uso: Listar y filtrar tareas, restringido a los proyectos de los que el usuario
/// autenticado es miembro.
/// </summary>
public class ListTasksUseCase
{
    private readonly ITareaRepository _repository;
    private readonly IProjectMembershipValidator _membershipValidator;

    public ListTasksUseCase(ITareaRepository repository, IProjectMembershipValidator membershipValidator)
    {
        _repository = repository;
        _membershipValidator = membershipValidator;
    }

    public async Task<ListTasksResponseDto> ExecuteAsync(
        Guid userId, TaskFilterDto filter, CancellationToken cancellationToken)
    {
        var accessibleProjectIds = await _membershipValidator.GetAccessibleProjectIdsAsync(userId, cancellationToken);

        var query = _repository.Query()
            .Where(t => accessibleProjectIds.Contains(t.Column!.ProjectId));

        // Filter by title (case-insensitive partial match)
        if (!string.IsNullOrEmpty(filter.Title))
        {
            var titleLower = filter.Title.ToLower();
            query = query.Where(t => t.Title.ToLower().Contains(titleLower));
        }

        // Filter by priorityId (exact match)
        if (filter.PriorityId.HasValue)
        {
            query = query.Where(t => t.PriorityId == filter.PriorityId.Value);
        }

        // Filter by assigneeId (exact match)
        if (filter.AssigneeId.HasValue)
        {
            query = query.Where(t => t.UserId == filter.AssigneeId.Value);
        }

        // Filter by columnId (exact match)
        if (filter.ColumnId.HasValue)
        {
            query = query.Where(t => t.ColumnId == filter.ColumnId.Value);
        }

        var page = filter.Page < 1 ? 1 : filter.Page;
        var pageSize = filter.PageSize switch
        {
            < 1 => 20,
            > 100 => 100,
            _ => filter.PageSize,
        };

        // Nota: se usan overloads sincronicos de LINQ (Count/ToList) en vez de CountAsync/
        // ToListAsync deliberadamente: Kanban.Application no referencia EF Core (Principio I),
        // asi que solo puede usar System.Linq.Queryable sobre el IQueryable expuesto por el
        // puerto ITareaRepository.
        var total = query.Count();

        var tasks = query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var items = tasks.Select(t => new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            PriorityId = t.PriorityId,
            AssigneeId = t.UserId,
            ColumnId = t.ColumnId,
            Order = t.Order,
            CreatedAt = t.CreatedAt,
        }).ToList();

        return new ListTasksResponseDto
        {
            Total = total,
            Page = page,
            PageSize = pageSize,
            Items = items,
        };
    }
}
