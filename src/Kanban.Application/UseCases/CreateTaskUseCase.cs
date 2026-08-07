using System.Text.Json;
using Kanban.Application.DTOs;
using Kanban.Application.Ports;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

/// <summary>
/// Caso de uso: Crear una nueva tarea.
/// Orquesta idempotencia, resolucion del proyecto via la columna, autorizacion por membresia,
/// creacion de la entidad y persistencia. No conoce detalles HTTP ni infraestructura: solo
/// puertos definidos en Domain/Application.
/// </summary>
public class CreateTaskUseCase
{
    private static readonly JsonSerializerOptions ResponseSerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly ITareaRepository _tareaRepository;
    private readonly IColumnaRepository _columnaRepository;
    private readonly IProjectMembershipValidator _membershipValidator;
    private readonly IIdempotencyKeyStore _idempotencyStore;
    private readonly IRealtimeNotifier _realtimeNotifier;
    private readonly TimeProvider _timeProvider;

    public CreateTaskUseCase(
        ITareaRepository tareaRepository,
        IColumnaRepository columnaRepository,
        IProjectMembershipValidator membershipValidator,
        IIdempotencyKeyStore idempotencyStore,
        IRealtimeNotifier realtimeNotifier,
        TimeProvider timeProvider)
    {
        _tareaRepository = tareaRepository;
        _columnaRepository = columnaRepository;
        _membershipValidator = membershipValidator;
        _idempotencyStore = idempotencyStore;
        _realtimeNotifier = realtimeNotifier;
        _timeProvider = timeProvider;
    }

    /// <summary>
    /// Ejecuta la creacion de una tarea, incluyendo el flujo de idempotencia via
    /// Idempotency-Key (ver contracts/idempotency-cache.md).
    /// </summary>
    /// <param name="userId">Identificador del usuario autenticado (del JWT).</param>
    /// <param name="idempotencyKey">Valor del encabezado Idempotency-Key.</param>
    /// <param name="requestFingerprint">Huella del cuerpo de la peticion, calculada por el Controller.</param>
    /// <param name="dto">DTO con datos de la tarea (ya validado por Controller).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>El desenlace de la operacion (creada, repetida, en conflicto o prohibida).</returns>
    public async Task<CreateTaskResult> ExecuteAsync(
        Guid userId,
        string idempotencyKey,
        string requestFingerprint,
        CreateTaskDto dto,
        CancellationToken cancellationToken)
    {
        var cached = await _idempotencyStore.GetAsync("tasks", idempotencyKey);
        if (cached is not null)
        {
            return cached.RequestFingerprint == requestFingerprint
                ? CreateTaskResult.Replayed(cached.Body)
                : CreateTaskResult.Conflict();
        }

        // La columna ya fue validada como existente por CreateTaskValidator; se vuelve a
        // consultar aqui para resolver su proyecto y decidir la autorizacion por membresia.
        var column = await _columnaRepository.GetByIdAsync(dto.ColumnId, cancellationToken);
        if (column is null)
        {
            return CreateTaskResult.Forbidden();
        }

        var canAccess = await _membershipValidator.CanUserAccessProjectAsync(userId, column.ProjectId);
        if (!canAccess)
        {
            return CreateTaskResult.Forbidden();
        }

        var now = _timeProvider.GetUtcNow();
        var task = new ColumnTask(
            Guid.NewGuid(),
            dto.Title,
            dto.Description,
            dto.PriorityId,
            dto.AssigneeId,
            dto.ColumnId,
            dto.Order,
            now,
            null);

        var created = await _tareaRepository.CreateAsync(task);
        await _tareaRepository.SaveChangesAsync();

        var response = MapToResponse(created);
        var responseBody = JsonSerializer.Serialize(response, ResponseSerializerOptions);

        await _idempotencyStore.SetAsync("tasks", idempotencyKey, new IdempotencyResponse
        {
            StatusCode = 201,
            ContentType = "application/json",
            Body = responseBody,
            RequestFingerprint = requestFingerprint,
            CachedAt = now.UtcDateTime,
            ExpiresAt = now.UtcDateTime.AddHours(24),
        });

        await _realtimeNotifier.NotifyBoardChangedAsync(column.ProjectId, "task.created", response, cancellationToken);

        return CreateTaskResult.Created(response);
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
