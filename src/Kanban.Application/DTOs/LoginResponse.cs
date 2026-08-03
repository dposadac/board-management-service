namespace Kanban.Application.DTOs;

/// <summary>
/// Resultado de un inicio de sesion correcto.
/// </summary>
/// <remarks>
/// FR-019: no expone el hash de la contraseña ni el identificador del usuario. Solo lo
/// imprescindible para que el cliente opere la sesion.
/// </remarks>
/// <param name="AccessToken">Token de acceso firmado.</param>
/// <param name="ExpiresAt">Momento de vencimiento del token, en UTC.</param>
/// <param name="DisplayName">Nombre para mostrar del usuario autenticado.</param>
public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, string DisplayName);
