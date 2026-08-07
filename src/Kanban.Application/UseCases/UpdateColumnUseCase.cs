using Kanban.Application.DTOs;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

public class UpdateColumnUseCase
{
    private readonly IColumnaRepository _repository;

    public UpdateColumnUseCase(IColumnaRepository repository)
    {
        _repository = repository;
    }

    public async Task<ColumnResponse?> ExecuteAsync(
        Guid id,
        UpdateColumnRequest request,
        CancellationToken cancellationToken)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return null;
        }

        var updated = new Column(
            id: existing.Id,
            name: request.Name,
            order: (int)request.Order,
            projectId: request.ProjectId,
            createdAt: existing.CreatedAt,
            updatedAt: DateTimeOffset.UtcNow);

        var result = await _repository.UpdateAsync(updated, cancellationToken);
        return result == null ? null : MapToResponse(result);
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
