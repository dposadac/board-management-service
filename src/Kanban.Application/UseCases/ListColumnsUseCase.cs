using Kanban.Application.DTOs;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

public class ListColumnsUseCase
{
    private readonly IColumnaRepository _repository;

    public ListColumnsUseCase(IColumnaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ListColumnsResponse> ExecuteAsync(
        string? nameFilter,
        Guid? projectIdFilter,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var (total, columns) = await _repository.ListAsync(
            nameFilter,
            projectIdFilter,
            page,
            pageSize,
            cancellationToken);

        return new ListColumnsResponse
        {
            Total = total,
            Page = page,
            PageSize = pageSize,
            Items = columns.Select(MapToResponse).ToList(),
        };
    }

    private static ColumnResponse MapToResponse(Column column)
    {
        return new ColumnResponse
        {
            Id = column.Id,
            Name = column.Name,
            Order = column.Order,
            ProjectId = column.ProjectId,
            CreatedAt = column.CreatedAt.UtcDateTime,
        };
    }
}
