using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

/// <summary>
/// Caso de uso: Eliminar una tarea existente (DELETE /api/tasks/{id}).
/// </summary>
public class DeleteTaskUseCase
{
    private readonly ITareaRepository _tareaRepository;
    private readonly IColumnaRepository _columnaRepository;
    private readonly IProjectMembershipValidator _membershipValidator;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public DeleteTaskUseCase(
        ITareaRepository tareaRepository,
        IColumnaRepository columnaRepository,
        IProjectMembershipValidator membershipValidator,
        IRealtimeNotifier realtimeNotifier)
    {
        _tareaRepository = tareaRepository;
        _columnaRepository = columnaRepository;
        _membershipValidator = membershipValidator;
        _realtimeNotifier = realtimeNotifier;
    }

    /// <summary>
    /// Ejecuta la eliminacion de una tarea existente.
    /// </summary>
    /// <param name="taskId">Identificador de la tarea a eliminar.</param>
    /// <param name="userId">Identificador del usuario autenticado (del JWT).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El desenlace de la operacion (eliminada, no encontrada o prohibida).</returns>
    public async Task<DeleteTaskOutcome> ExecuteAsync(Guid taskId, Guid userId, CancellationToken cancellationToken)
    {
        var existing = await _tareaRepository.GetByIdAsync(taskId, cancellationToken);
        if (existing is null)
        {
            return DeleteTaskOutcome.NotFound;
        }

        var column = await _columnaRepository.GetByIdAsync(existing.ColumnId, cancellationToken);
        if (column is null)
        {
            return DeleteTaskOutcome.Forbidden;
        }

        var canAccess = await _membershipValidator.CanUserAccessProjectAsync(userId, column.ProjectId);
        if (!canAccess)
        {
            return DeleteTaskOutcome.Forbidden;
        }

        var deleted = await _tareaRepository.DeleteAsync(taskId);
        if (!deleted)
        {
            return DeleteTaskOutcome.NotFound;
        }

        await _tareaRepository.SaveChangesAsync();

        await _realtimeNotifier.NotifyBoardChangedAsync(
            column.ProjectId, "task.deleted", new { id = taskId }, cancellationToken);

        return DeleteTaskOutcome.Deleted;
    }
}
