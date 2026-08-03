namespace Kanban.Application.UseCases;

/// <summary>
/// Desenlace posible de un intento de inicio de sesion.
/// </summary>
public enum LoginResult
{
    /// <summary>Credenciales validas; se emitio un token.</summary>
    Success = 0,

    /// <summary>La peticion no cumple las validaciones minimas.</summary>
    ValidationError = 1,

    /// <summary>
    /// Credenciales invalidas. No distingue entre usuario inexistente y contraseña
    /// incorrecta, por exigencia de FR-017.
    /// </summary>
    InvalidCredentials = 2,
}
