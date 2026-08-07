using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FluentValidation;
using Kanban.Api.Extensions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers.Tasks;

/// <summary>
/// Endpoint POST /api/tasks para crear una nueva tarea.
/// Requiere JWT válido, valida formato e idempotencia, invoca caso de uso.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public class CreateTaskController : ControllerBase
{
    private static readonly JsonSerializerOptions _fingerprintSerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly CreateTaskUseCase _useCase;
    private readonly IValidator<CreateTaskDto> _validator;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="CreateTaskController"/>.
    /// </summary>
    /// <param name="useCase">Caso de uso de creacion de tareas.</param>
    /// <param name="validator">Validador de formato y referencias de <see cref="CreateTaskDto"/>.</param>
    public CreateTaskController(CreateTaskUseCase useCase, IValidator<CreateTaskDto> validator)
    {
        _useCase = useCase;
        _validator = validator;
    }

    /// <summary>
    /// Crea una nueva tarea.
    /// </summary>
    /// <remarks>
    /// Requiere encabezado Idempotency-Key. El servidor genera id y createdAt.
    /// Si se reenvia con la misma Idempotency-Key y cuerpo, devuelve respuesta cacheada (201).
    /// Si se reenvia con la misma clave pero cuerpo diferente, devuelve 409 Conflict.
    /// </remarks>
    /// <param name="dto">Datos de la tarea (title, description, priorityId, assigneeId, columnId, order).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>201 Created con la tarea generada.</returns>
    /// <response code="201">Tarea creada exitosamente.</response>
    /// <response code="400">Validación fallida (campos inválidos, referencias inexistentes o encabezado Idempotency-Key ausente).</response>
    /// <response code="401">Sin autenticación (JWT inválido o ausente).</response>
    /// <response code="403">El usuario autenticado no es miembro del proyecto de la columna indicada.</response>
    /// <response code="409">Idempotency-Key ya usada con datos diferentes.</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return this.ApiUnauthorized();
        }

        if (!Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKeyValues) ||
            string.IsNullOrWhiteSpace(idempotencyKeyValues.ToString()))
        {
            return this.ApiValidationError("Idempotency-Key", "El encabezado Idempotency-Key es obligatorio.");
        }

        var idempotencyKey = idempotencyKeyValues.ToString();

        var validationResult = await _validator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return this.ApiValidationError(validationResult);
        }

        var requestFingerprint = ComputeFingerprint(dto);

        var result = await _useCase.ExecuteAsync(userId, idempotencyKey, requestFingerprint, dto, cancellationToken);

        return result.Outcome switch
        {
            CreateTaskOutcome.Created => CreatedAtAction(nameof(CreateTask), result.Task),
            CreateTaskOutcome.Replayed => new ContentResult
            {
                StatusCode = StatusCodes.Status201Created,
                Content = result.CachedBody,
                ContentType = "application/json",
            },
            CreateTaskOutcome.Conflict => this.ApiConflict("La Idempotency-Key ya fue utilizada previamente con datos diferentes."),
            CreateTaskOutcome.Forbidden => this.ApiForbidden(),
            _ => throw new InvalidOperationException($"Desenlace no soportado: {result.Outcome}."),
        };
    }

    private static string ComputeFingerprint(CreateTaskDto dto)
    {
        var canonicalJson = JsonSerializer.Serialize(dto, _fingerprintSerializerOptions);
        var hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(canonicalJson));
        return Convert.ToHexString(hashBytes);
    }
}
