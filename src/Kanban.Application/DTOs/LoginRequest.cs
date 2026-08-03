namespace Kanban.Application.DTOs;

/// <summary>
/// Credenciales de inicio de sesion.
/// </summary>
/// <param name="Email">Correo de inicio de sesion.</param>
/// <param name="Password">Contraseña en claro.</param>
public sealed record LoginRequest(string Email, string Password);
