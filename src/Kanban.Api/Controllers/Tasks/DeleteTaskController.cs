using System.Security.Claims;
using Kanban.Api.Extensions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers.Tasks;

/// <summary>
/// Endpoint DELETE /api/tasks/{id} para eliminar una tarea existente.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public class DeleteTaskController : ControllerBase
{
    private readonly DeleteTaskUseCase _useCase;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="DeleteTaskController"/>.
    /// </summary>
    /// <param name="useCase">Caso de uso de eliminacion de tareas.</param>
    public DeleteTaskController(DeleteTaskUseCase useCase)
    {
        _useCase = useCase;
    }

    /// <summary>
    /// Elimina una tarea existente.
    /// </summary>
    /// <remarks>
    /// DELETE es idempotente: repetir la peticion sobre una tarea ya eliminada responde 404 de
    /// forma consistente, nunca un error de servidor.
    /// </remarks>
    /// <param name="id">Identificador de la tarea a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>204 No Content si la eliminacion fue exitosa.</returns>
    /// <response code="204">Tarea eliminada exitosamente.</response>
    /// <response code="401">Sin autenticación (JWT inválido o ausente).</response>
    /// <response code="403">El usuario autenticado no es miembro del proyecto de la tarea.</response>
    /// <response code="404">La tarea no existe o ya fue eliminada.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return this.ApiUnauthorized();
        }

        var outcome = await _useCase.ExecuteAsync(id, userId, cancellationToken);

        return outcome switch
        {
            DeleteTaskOutcome.Deleted => NoContent(),
            DeleteTaskOutcome.NotFound => this.ApiNotFound(),
            DeleteTaskOutcome.Forbidden => this.ApiForbidden(),
            _ => throw new InvalidOperationException($"Desenlace no soportado: {outcome}."),
        };
    }
}
