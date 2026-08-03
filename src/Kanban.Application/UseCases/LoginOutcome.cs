using Kanban.Application.DTOs;

namespace Kanban.Application.UseCases;

/// <summary>
/// Resultado de <see cref="LoginUseCase"/>: un desenlace y, si fue correcto, su respuesta.
/// </summary>
/// <param name="Result">Desenlace del intento.</param>
/// <param name="Response">Respuesta, presente solo cuando el desenlace es correcto.</param>
public sealed record LoginOutcome(LoginResult Result, LoginResponse? Response)
{
    /// <summary>
    /// Crea un desenlace correcto.
    /// </summary>
    /// <param name="response">Respuesta del inicio de sesion.</param>
    /// <returns>Desenlace correcto.</returns>
    public static LoginOutcome Success(LoginResponse response) => new(LoginResult.Success, response);

    /// <summary>
    /// Crea un desenlace de fallo de validacion.
    /// </summary>
    /// <returns>Desenlace de validacion.</returns>
    public static LoginOutcome ValidationError() => new(LoginResult.ValidationError, null);

    /// <summary>
    /// Crea un desenlace de credenciales invalidas.
    /// </summary>
    /// <returns>Desenlace de credenciales invalidas.</returns>
    public static LoginOutcome InvalidCredentials() => new(LoginResult.InvalidCredentials, null);
}
