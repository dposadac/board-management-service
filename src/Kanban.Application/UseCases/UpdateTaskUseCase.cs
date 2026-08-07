using Kanban.Application.DTOs;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

/// <summary>
/// Caso de uso: Actualizar una tarea existente (reemplazo completo, PUT /api/tasks/{id}).
/// </summary>
public class UpdateTaskUseCase
{
    private readonly ITareaRepository _tareaRepository;
    private readonly IColumnaRepository _columnaRepository;
    private readonly IProjectMembershipValidator _membershipValidator;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly TimeProvider _timeProvider;

    public UpdateTaskUseCase(
        ITareaRepository tareaRepository,
        IColumnaRepository columnaRepository,
        IProjectMembershipValidator membershipValidator,
        IRealtimeNotifier realtimeNotifier,
        TimeProvider timeProvider)
    {
        _tareaRepository = tareaRepository;
        _columnaRepository = columnaRepository;
        _membershipValidator = membershipValidator;
        _realtimeNotifier = realtimeNotifier;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Ejecuta el reemplazo completo de una tarea existente.
    /// </summary>
    /// <param name="taskId">Identificador de la tarea a actualizar.</param>
    /// <param name="userId">Identificador del usuario autenticado (del JWT).</param>
    /// <param name="dto">DTO con los nuevos datos de la tarea (ya validado por Controller).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El desenlace de la operacion (actualizada, no encontrada o prohibida).</returns>
    public async Task<UpdateTaskResult> ExecuteAsync(
        Guid taskId, Guid userId, CreateTaskDto dto, CancellationToken cancellationToken)
    {
        var existing = await _tareaRepository.GetByIdAsync(taskId, cancellationToken);
        if (existing is null)
        {
            return UpdateTaskResult.NotFound();
        }

        // El proyecto se resuelve via la columna DESTINO (dto.ColumnId), no la actual: si el
        // PUT mueve la tarea a otra columna, la autorizacion se decide sobre el proyecto al que
        // va a quedar asignada.
        var targetColumn = await _columnaRepository.GetByIdAsync(dto.ColumnId, cancellationToken);
        if (targetColumn is null)
        {
            return UpdateTaskResult.Forbidden();
        }

        var canAccess = await _membershipValidator.CanUserAccessProjectAsync(userId, targetColumn.ProjectId);
        if (!canAccess)
        {
            return UpdateTaskResult.Forbidden();
        }

        var now = _timeProvider.GetUtcNow();
        var updated = new ColumnTask(
            existing.Id,
            dto.Title,
            dto.Description,
            dto.PriorityId,
            dto.AssigneeId,
            dto.ColumnId,
            dto.Order,
            existing.CreatedAt,
            now);

        var saved = await _tareaRepository.UpdateAsync(updated);
        await _tareaRepository.SaveChangesAsync();

        var response = MapToResponse(saved ?? updated);

        await _realtimeNotifier.NotifyBoardChangedAsync(targetColumn.ProjectId, "task.updated", response, cancellationToken);

        return UpdateTaskResult.Updated(response);
    }

    private static TaskResponseDto MapToResponse(ColumnTask task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        PriorityId = task.PriorityId,
        AssigneeId = task.UserId,
        ColumnId = task.ColumnId,
        Order = task.Order,
        CreatedAt = task.CreatedAt,
    };
}
