using System.Security.Claims;
using Kanban.Api.Extensions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Application.Validators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers.Tasks;

/// <summary>
/// Endpoint PUT /api/tasks/{id} para actualizar por completo una tarea existente.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public class UpdateTaskController : ControllerBase
{
    private readonly UpdateTaskUseCase _useCase;
    private readonly UpdateTaskValidator _validator;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="UpdateTaskController"/>.
    /// </summary>
    /// <param name="useCase">Caso de uso de actualizacion de tareas.</param>
    /// <param name="validator">Validador de formato y referencias de la tarea actualizada.</param>
    public UpdateTaskController(UpdateTaskUseCase useCase, UpdateTaskValidator validator)
    {
        _useCase = useCase;
        _validator = validator;
    }

    /// <summary>
    /// Reemplaza por completo una tarea existente.
    /// </summary>
    /// <remarks>
    /// PUT es idempotente: repetir la misma peticion con el mismo cuerpo produce siempre el
    /// mismo estado final.
    /// </remarks>
    /// <param name="id">Identificador de la tarea a actualizar.</param>
    /// <param name="dto">Nuevos datos de la tarea (reemplazo completo).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>200 OK con la tarea actualizada.</returns>
    /// <response code="200">Tarea actualizada exitosamente.</response>
    /// <response code="400">Validación fallida (campos inválidos o referencias inexistentes).</response>
    /// <response code="401">Sin autenticación (JWT inválido o ausente).</response>
    /// <response code="403">El usuario autenticado no es miembro del proyecto de la tarea.</response>
    /// <response code="404">No existe ninguna tarea con el identificador indicado.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(TaskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(Guid id, [FromBody] CreateTaskDto dto, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(dto, cancellationToken);
        if (!validationResult.IsValid)
        {
            return this.ApiValidationError(validationResult);
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return this.ApiUnauthorized();
        }

        var result = await _useCase.ExecuteAsync(id, userId, dto, cancellationToken);

        return result.Outcome switch
        {
            UpdateTaskOutcome.Updated => Ok(result.Task),
            UpdateTaskOutcome.NotFound => this.ApiNotFound(),
            UpdateTaskOutcome.Forbidden => this.ApiForbidden(),
            _ => throw new InvalidOperationException($"Desenlace no soportado: {result.Outcome}."),
        };
    }
}
