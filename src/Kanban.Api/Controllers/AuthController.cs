using Kanban.Application.DTOs;
using Kanban.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace Kanban.Api.Controllers;

/// <summary>
/// Autenticacion de usuarios.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly LoginUseCase _login;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="AuthController"/>.
    /// </summary>
    /// <param name="login">Caso de uso de inicio de sesion.</param>
    public AuthController(LoginUseCase login)
    {
        _login = login;
    }

    /// <summary>
    /// Inicia sesion y emite un token de acceso.
    /// </summary>
    /// <remarks>
    /// Las credenciales invalidas devuelven siempre la misma respuesta, exista o no el correo,
    /// para no permitir enumerar cuentas validas.
    /// </remarks>
    /// <param name="request">Correo y contraseña.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Token de acceso y su vencimiento.</returns>
    /// <response code="200">Credenciales validas. Devuelve el token y su vencimiento.</response>
    /// <response code="400">La peticion no incluye correo o contraseña.</response>
    /// <response code="401">Credenciales invalidas.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> LoginAsync(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var outcome = await _login.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);

        return outcome.Result switch
        {
            LoginResult.Success => Ok(outcome.Response),
            LoginResult.ValidationError => Problem(
                title: "Datos de acceso incompletos",
                detail: "El correo y la contraseña son obligatorios.",
                statusCode: StatusCodes.Status400BadRequest),
            _ => Problem(
                title: "Credenciales invalidas",
                detail: "El correo o la contraseña no son correctos.",
                statusCode: StatusCodes.Status401Unauthorized),
        };
    }
}
