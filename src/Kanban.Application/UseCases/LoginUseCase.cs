using Kanban.Application.DTOs;
using Kanban.Domain.Ports;

namespace Kanban.Application.UseCases;

/// <summary>
/// Valida credenciales contra los usuarios registrados y emite un token de acceso.
/// </summary>
public sealed class LoginUseCase
{
    /// <summary>
    /// Hash señuelo con el que se verifica cuando el correo no existe. Su unico proposito es
    /// que ambas rutas de fallo ejecuten un BCrypt completo: sin el, la diferencia de latencia
    /// permitiria enumerar cuentas validas (FR-017).
    /// </summary>
    private const string DecoyHash = "$2a$12$M7wKQ0oPmJ2hZ5oQY8mF9uGH3kR1sT6vW9xY2zA4bC6dE8fG0hI2K";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenProvider _tokens;

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="LoginUseCase"/>.
    /// </summary>
    /// <param name="users">Puerto de acceso a usuarios.</param>
    /// <param name="hasher">Puerto de verificacion de contraseñas.</param>
    /// <param name="tokens">Puerto de emision de tokens.</param>
    public LoginUseCase(IUserRepository users, IPasswordHasher hasher, ITokenProvider tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    /// <summary>
    /// Ejecuta el inicio de sesion.
    /// </summary>
    /// <param name="request">Credenciales recibidas.</param>
    /// <param name="cancellationToken">Token de cancelacion.</param>
    /// <returns>Desenlace del intento.</returns>
    public async Task<LoginOutcome> ExecuteAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return LoginOutcome.ValidationError();
        }

        var user = await _users.FindByEmailAsync(request.Email, cancellationToken).ConfigureAwait(false);

        // Se verifica siempre, exista o no el usuario, para que ambas rutas tarden lo mismo.
        var passwordMatches = _hasher.Verify(request.Password, user?.PasswordHash ?? DecoyHash);

        if (user is null || !passwordMatches)
        {
            return LoginOutcome.InvalidCredentials();
        }

        var token = _tokens.Issue(user);

        return LoginOutcome.Success(new LoginResponse(token.AccessToken, token.ExpiresAt, user.DisplayName));
    }
}
