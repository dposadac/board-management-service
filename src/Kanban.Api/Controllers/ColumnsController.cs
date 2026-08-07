using FluentValidation;
using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Kanban.Application.Validators;
using Kanban.Domain.Exceptions;
using Kanban.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

/// <summary>
/// Gestión CRUD de columnas del tablero Kanban.
/// Todos los endpoints requieren JWT Bearer authentication.
/// </summary>
[ApiController]
[Route("api/columns")]
public class ColumnsController : ControllerBase
{
    private readonly CreateColumnUseCase _createUseCase;
    private readonly ListColumnsUseCase _listUseCase;
    private readonly UpdateColumnUseCase _updateUseCase;
    private readonly DeleteColumnUseCase _deleteUseCase;
    private readonly CreateColumnValidator _createValidator;
    private readonly UpdateColumnValidator _updateValidator;
    private readonly IdempotencyCache _idempotencyCache;
    private readonly ILogger<ColumnsController> _logger;

    /// <summary>
    /// Inicializa una nueva instancia del controlador de columnas.
    /// </summary>
    /// <param name="createUseCase">Caso de uso para crear columnas.</param>
    /// <param name="listUseCase">Caso de uso para listar columnas.</param>
    /// <param name="updateUseCase">Caso de uso para actualizar columnas.</param>
    /// <param name="deleteUseCase">Caso de uso para eliminar columnas.</param>
    /// <param name="createValidator">Validador para crear columnas.</param>
    /// <param name="updateValidator">Validador para actualizar columnas.</param>
    /// <param name="idempotencyCache">Servicio de caché de idempotencia.</param>
    /// <param name="logger">Logger para registrar errores.</param>
    public ColumnsController(
        CreateColumnUseCase createUseCase,
        ListColumnsUseCase listUseCase,
        UpdateColumnUseCase updateUseCase,
        DeleteColumnUseCase deleteUseCase,
        CreateColumnValidator createValidator,
        UpdateColumnValidator updateValidator,
        IdempotencyCache idempotencyCache,
        ILogger<ColumnsController> logger)
    {
        _createUseCase = createUseCase;
        _listUseCase = listUseCase;
        _updateUseCase = updateUseCase;
        _deleteUseCase = deleteUseCase;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _idempotencyCache = idempotencyCache;
        _logger = logger;
    }

    /// <summary>
    /// Crea una nueva columna en el proyecto especificado.
    /// Soporta idempotencia mediante Idempotency-Key header.
    /// </summary>
    /// <param name="request">Datos de la columna a crear.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>La columna creada con su ID generado.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(ColumnResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> CreateColumn(
        [FromBody] CreateColumnRequest request,
        CancellationToken cancellationToken)
    {
        // Verificar Idempotency-Key header
        if (!Request.Headers.TryGetValue("Idempotency-Key", out var idempotencyKey) || string.IsNullOrWhiteSpace(idempotencyKey))
        {
            var error = new ErrorResponse
            {
                Status = 400,
                Error = "ValidationError",
                Message = "Los datos enviados no son válidos.",
                Details = new List<ErrorDetail>
                {
                    new ErrorDetail
                    {
                        Field = "Idempotency-Key",
                        Message = "El encabezado Idempotency-Key es obligatorio.",
                    },
                },
            };
            return BadRequest(error);
        }

        // Validar entrada
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var error = new ErrorResponse
            {
                Status = 400,
                Error = "ValidationError",
                Message = "Los datos enviados no son válidos.",
                Details = validationResult.Errors
                    .Select(f => new ErrorDetail { Field = f.PropertyName, Message = f.ErrorMessage, })
                    .ToList(),
            };
            return BadRequest(error);
        }

        // Verificar idempotencia - si la key ya fue usada
        var cached = _idempotencyCache.TryGet<ColumnResponse>(idempotencyKey.ToString());

        if (cached != null)
        {
            // Verificar si el body es igual
            var requestHash = GetRequestHash(request);
            var originalHash = _idempotencyCache.GetRequestBodyHash(idempotencyKey.ToString());

            if (originalHash != requestHash)
            {
                // Conflict: misma key, datos diferentes
                var conflictError = new ErrorResponse
                {
                    Status = 409,
                    Error = "Conflict",
                    Message = "La Idempotency-Key ya fue utilizada previamente con datos diferentes.",
                };
                return Conflict(conflictError);
            }

            // Same key, same data: return cached response
            return CreatedAtAction(nameof(CreateColumn), new { id = cached.Id }, cached);
        }

        try
        {
            var result = await _createUseCase.ExecuteAsync(request, cancellationToken);

            // Guardar en caché
            _idempotencyCache.Set(idempotencyKey.ToString(), result);
            _idempotencyCache.SetRequestBodyHash(idempotencyKey.ToString(), GetRequestHash(request));

            return CreatedAtAction(nameof(CreateColumn), new { id = result.Id }, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating column");
            return StatusCode(500, new ErrorResponse
            {
                Status = 500,
                Error = "InternalError",
                Message = "Error interno del servidor.",
            });
        }
    }

    /// <summary>
    /// Lista columnas con filtrado y paginación opcionales.
    /// </summary>
    /// <param name="name">Filtro de nombre (búsqueda parcial, case-insensitive).</param>
    /// <param name="projectId">Filtro de ID de proyecto.</param>
    /// <param name="page">Número de página (por defecto 1).</param>
    /// <param name="pageSize">Tamaño de página (por defecto 20, máximo 100).</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>Lista paginada de columnas.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ListColumnsResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> ListColumns(
        [FromQuery] string? name,
        [FromQuery] Guid? projectId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (pageSize < 1 || pageSize > 100)
        {
            var error = new ErrorResponse
            {
                Status = 400,
                Error = "ValidationError",
                Message = "Los datos enviados no son válidos.",
                Details = new List<ErrorDetail>
                {
                    new ErrorDetail
                    {
                        Field = "pageSize",
                        Message = "El tamaño de página debe estar entre 1 y 100.",
                    },
                },
            };
            return BadRequest(error);
        }

        try
        {
            var result = await _listUseCase.ExecuteAsync(name, projectId, page, pageSize, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing columns");
            return StatusCode(500, new ErrorResponse
            {
                Status = 500,
                Error = "InternalError",
                Message = "Error interno del servidor.",
            });
        }
    }

    /// <summary>
    /// Actualiza una columna existente.
    /// </summary>
    /// <param name="id">ID de la columna a actualizar.</param>
    /// <param name="request">Datos actualizados de la columna.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>La columna actualizada.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ColumnResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> UpdateColumn(
        Guid id,
        [FromBody] UpdateColumnRequest request,
        CancellationToken cancellationToken)
    {
        // Validar entrada
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var error = new ErrorResponse
            {
                Status = 400,
                Error = "ValidationError",
                Message = "Los datos enviados no son válidos.",
                Details = validationResult.Errors
                    .Select(f => new ErrorDetail { Field = f.PropertyName, Message = f.ErrorMessage, })
                    .ToList(),
            };
            return BadRequest(error);
        }

        try
        {
            var result = await _updateUseCase.ExecuteAsync(id, request, cancellationToken);
            if (result == null)
            {
                var error = new ErrorResponse
                {
                    Status = 404,
                    Error = "NotFound",
                    Message = "No se encontró la columna solicitada.",
                };
                return NotFound(error);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating column {ColumnId}", id);
            return StatusCode(500, new ErrorResponse
            {
                Status = 500,
                Error = "InternalError",
                Message = "Error interno del servidor.",
            });
        }
    }

    /// <summary>
    /// Elimina una columna.
    /// No puede eliminarse si contiene tareas asociadas.
    /// </summary>
    /// <param name="id">ID de la columna a eliminar.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    /// <returns>204 No Content si se eliminó correctamente.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ErrorResponse))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ErrorResponse))]
    public async Task<IActionResult> DeleteColumn(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _deleteUseCase.ExecuteAsync(id, cancellationToken);
            if (!result)
            {
                var error = new ErrorResponse
                {
                    Status = 404,
                    Error = "NotFound",
                    Message = "No se encontró la columna solicitada.",
                };
                return NotFound(error);
            }

            return NoContent();
        }
        catch (ColumnaConTareasException)
        {
            var error = new ErrorResponse
            {
                Status = 409,
                Error = "Conflict",
                Message = "No se puede eliminar una columna que contiene tareas.",
            };
            return Conflict(error);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting column {ColumnId}", id);
            return StatusCode(500, new ErrorResponse
            {
                Status = 500,
                Error = "InternalError",
                Message = "Error interno del servidor.",
            });
        }
    }

    private static string GetRequestHash(object request)
    {
        var json = System.Text.Json.JsonSerializer.Serialize(request);
        using (var sha = System.Security.Cryptography.SHA256.Create())
        {
            var hashedBytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(json));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
