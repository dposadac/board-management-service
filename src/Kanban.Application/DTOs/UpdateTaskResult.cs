namespace Kanban.Application.DTOs;

/// <summary>
/// Envoltorio del resultado de <see cref="UseCases.UpdateTaskUseCase"/>, para que el Controller
/// decida el codigo HTTP sin que el caso de uso conozca detalles HTTP (Principio I).
/// </summary>
public sealed class UpdateTaskResult
{
    private UpdateTaskResult(UpdateTaskOutcome outcome, TaskResponseDto? task)
    {
        Outcome = outcome;
        Task = task;
    }

    /// <summary>Gets el desenlace de la operacion.</summary>
    public UpdateTaskOutcome Outcome { get; }

    /// <summary>Gets la tarea actualizada, presente solo cuando <see cref="Outcome"/> es <see cref="UpdateTaskOutcome.Updated"/>.</summary>
    public TaskResponseDto? Task { get; }

    /// <summary>Crea un resultado de actualizacion exitosa.</summary>
    /// <param name="task">Tarea actualizada.</param>
    /// <returns>Resultado con desenlace <see cref="UpdateTaskOutcome.Updated"/>.</returns>
    public static UpdateTaskResult Updated(TaskResponseDto task) => new(UpdateTaskOutcome.Updated, task);

    /// <summary>Crea un resultado de tarea no encontrada.</summary>
    /// <returns>Resultado con desenlace <see cref="UpdateTaskOutcome.NotFound"/>.</returns>
    public static UpdateTaskResult NotFound() => new(UpdateTaskOutcome.NotFound, null);

    /// <summary>Crea un resultado de autorizacion denegada.</summary>
    /// <returns>Resultado con desenlace <see cref="UpdateTaskOutcome.Forbidden"/>.</returns>
    public static UpdateTaskResult Forbidden() => new(UpdateTaskOutcome.Forbidden, null);
}
