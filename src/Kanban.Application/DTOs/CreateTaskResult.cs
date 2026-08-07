namespace Kanban.Application.DTOs;

/// <summary>
/// Envoltorio del resultado de <see cref="UseCases.CreateTaskUseCase"/>, para que el Controller
/// decida el codigo HTTP sin que el caso de uso conozca detalles HTTP (Principio I).
/// </summary>
public sealed class CreateTaskResult
{
    private CreateTaskResult(CreateTaskOutcome outcome, TaskResponseDto? task, string? cachedBody)
    {
        Outcome = outcome;
        Task = task;
        CachedBody = cachedBody;
    }

    /// <summary>Gets el desenlace de la operacion.</summary>
    public CreateTaskOutcome Outcome { get; }

    /// <summary>Gets la tarea creada, presente solo cuando <see cref="Outcome"/> es <see cref="CreateTaskOutcome.Created"/>.</summary>
    public TaskResponseDto? Task { get; }

    /// <summary>Gets el cuerpo JSON cacheado a repetir, presente solo cuando <see cref="Outcome"/> es <see cref="CreateTaskOutcome.Replayed"/>.</summary>
    public string? CachedBody { get; }

    /// <summary>Crea un resultado de creacion exitosa.</summary>
    /// <param name="task">Tarea creada.</param>
    /// <returns>Resultado con desenlace <see cref="CreateTaskOutcome.Created"/>.</returns>
    public static CreateTaskResult Created(TaskResponseDto task) => new(CreateTaskOutcome.Created, task, null);

    /// <summary>Crea un resultado de repeticion idempotente.</summary>
    /// <param name="cachedBody">Cuerpo JSON cacheado a repetir.</param>
    /// <returns>Resultado con desenlace <see cref="CreateTaskOutcome.Replayed"/>.</returns>
    public static CreateTaskResult Replayed(string cachedBody) => new(CreateTaskOutcome.Replayed, null, cachedBody);

    /// <summary>Crea un resultado de conflicto de idempotencia.</summary>
    /// <returns>Resultado con desenlace <see cref="CreateTaskOutcome.Conflict"/>.</returns>
    public static CreateTaskResult Conflict() => new(CreateTaskOutcome.Conflict, null, null);

    /// <summary>Crea un resultado de autorizacion denegada.</summary>
    /// <returns>Resultado con desenlace <see cref="CreateTaskOutcome.Forbidden"/>.</returns>
    public static CreateTaskResult Forbidden() => new(CreateTaskOutcome.Forbidden, null, null);
}
