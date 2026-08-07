using System.Security.Claims;
using Kanban.Api.Extensions;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers.Tasks;

/// <summary>
/// Endpoint GET /api/tasks para listar tareas con filtros y paginacion.
/// </summary>
[ApiController]
[Route("api/tasks")]
[Authorize]
public class ListTasksController : ControllerBase
{
    private readonly ListTasksUseCase _useCase;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="ListTasksController"/>.
    /// </summary>
    /// <param name="useCase">Caso de uso de listado de tareas.</param>
    public ListTasksController(ListTasksUseCase useCase)
    {
        _useCase = useCase;
    }

    /// <summary>
    /// Lista todas las tareas con filtros y paginacion.
    /// </summary>
    /// <remarks>
    /// Parametros de filtro opcionales: title (partial match, case-insensitive),
    /// priorityId, assigneeId, columnId (exact match).
    /// Paginacion: page (default 1), pageSize (default 20, max 100).
    /// El listado siempre se restringe a los proyectos de los que el usuario autenticado es miembro.
    /// </remarks>
    /// <param name="filter">Filtros y paginacion (puede ser nulo para defaults).</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>200 OK con lista de tareas.</returns>
    /// <response code="200">Tareas obtenidas exitosamente.</response>
    /// <response code="401">Sin autenticacion.</response>
    [HttpGet]
    [ProducesResponseType(typeof(ListTasksResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ListTasks([FromQuery] TaskFilterDto? filter, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return this.ApiUnauthorized();
        }

        var filterRequest = filter ?? new TaskFilterDto();
        var result = await _useCase.ExecuteAsync(userId, filterRequest, cancellationToken);
        return Ok(result);
    }
}
