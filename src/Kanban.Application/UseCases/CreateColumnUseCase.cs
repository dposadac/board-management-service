using Kanban.Application.DTOs;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

public class CreateColumnUseCase
{
    private readonly IColumnaRepository _repository;

    public CreateColumnUseCase(IColumnaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ColumnResponse> ExecuteAsync(
        CreateColumnRequest request,
        CancellationToken cancellationToken)
    {
        var column = new Column(
            id: Guid.NewGuid(),
            name: request.Name,
            order: (int)request.Order,
            projectId: request.ProjectId,
            createdAt: DateTimeOffset.UtcNow,
            updatedAt: null);

        var created = await _repository.CreateAsync(column, cancellationToken);

        return MapToResponse(created);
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
