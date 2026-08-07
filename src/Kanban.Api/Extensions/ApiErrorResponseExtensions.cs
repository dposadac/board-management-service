using FluentValidation.Results;
using Kanban.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Extensions;

/// <summary>
/// Construye respuestas de error en el formato estandar (<see cref="ApiErrorResponse"/>) sin
/// duplicar esa construccion en cada Controller (Principio VI).
/// </summary>
public static class ApiErrorResponseExtensions
{
    /// <summary>
    /// 400 Bad Request a partir de un resultado de FluentValidation.
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <param name="validationResult">Resultado de la validacion con uno o mas errores.</param>
    /// <returns>400 Bad Request con el detalle de cada campo invalido.</returns>
    public static IActionResult ApiValidationError(this ControllerBase controller, ValidationResult validationResult) =>
        controller.BadRequest(new ApiErrorResponse
        {
            Status = StatusCodes.Status400BadRequest,
            Error = "ValidationError",
            Message = "Los datos enviados no son válidos.",
            Details = validationResult.Errors
                .Select(e => new ApiErrorDetail { Field = e.PropertyName, Message = e.ErrorMessage })
                .ToList(),
        });

    /// <summary>
    /// 400 Bad Request con un unico campo invalido (ej. encabezado ausente).
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <param name="field">Nombre del campo invalido.</param>
    /// <param name="message">Mensaje de error en español.</param>
    /// <returns>400 Bad Request con el detalle de ese campo.</returns>
    public static IActionResult ApiValidationError(this ControllerBase controller, string field, string message) =>
        controller.BadRequest(new ApiErrorResponse
        {
            Status = StatusCodes.Status400BadRequest,
            Error = "ValidationError",
            Message = message,
            Details = [new ApiErrorDetail { Field = field, Message = message }],
        });

    /// <summary>
    /// 401 Unauthorized en el formato estandar.
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <returns>401 Unauthorized.</returns>
    public static IActionResult ApiUnauthorized(this ControllerBase controller) =>
        controller.Unauthorized(new ApiErrorResponse
        {
            Status = StatusCodes.Status401Unauthorized,
            Error = "Unauthorized",
            Message = "No autorizado. Verifica tu token de autenticación.",
        });

    /// <summary>
    /// 403 Forbidden en el formato estandar.
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <returns>403 Forbidden.</returns>
    public static IActionResult ApiForbidden(this ControllerBase controller) =>
        controller.StatusCode(StatusCodes.Status403Forbidden, new ApiErrorResponse
        {
            Status = StatusCodes.Status403Forbidden,
            Error = "Forbidden",
            Message = "No tienes permiso para operar sobre este proyecto.",
        });

    /// <summary>
    /// 404 Not Found en el formato estandar.
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <returns>404 Not Found.</returns>
    public static IActionResult ApiNotFound(this ControllerBase controller) =>
        controller.NotFound(new ApiErrorResponse
        {
            Status = StatusCodes.Status404NotFound,
            Error = "NotFound",
            Message = "No se encontro la tarea solicitada.",
        });

    /// <summary>
    /// 409 Conflict en el formato estandar.
    /// </summary>
    /// <param name="controller">Controller desde el que se invoca.</param>
    /// <param name="message">Mensaje de error en español.</param>
    /// <returns>409 Conflict.</returns>
    public static IActionResult ApiConflict(this ControllerBase controller, string message) =>
        controller.Conflict(new ApiErrorResponse
        {
            Status = StatusCodes.Status409Conflict,
            Error = "Conflict",
            Message = message,
        });
}
