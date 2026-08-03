using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Kanban.Domain.Entities;
using Kanban.Domain.Ports;
using Kanban.Domain.ValueObjects;
using Kanban.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Kanban.Infrastructure.Auth;

/// <summary>
/// Emite tokens JWT firmados con HS256.
/// </summary>
public sealed class JwtTokenProvider : ITokenProvider
{
    private readonly JwtOptions _options;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="JwtTokenProvider"/>.
    /// </summary>
    /// <param name="options">Opciones de JWT.</param>
    /// <param name="clock">Fuente de tiempo, sustituible en pruebas.</param>
    public JwtTokenProvider(IOptions<JwtOptions> options, TimeProvider clock)
    {
        _options = options.Value;
        _clock = clock;
    }

    /// <inheritdoc />
    public IssuedToken Issue(User user)
    {
        var issuedAt = _clock.GetUtcNow();
        var expiresAt = issuedAt.AddMinutes(_options.ExpiryMinutes);

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret)),
            SecurityAlgorithms.HmacSha256);

        // Sin claim de rol: esta HU no introduce autorizacion (FR-012b).
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(JwtRegisteredClaimNames.Name, user.DisplayName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: issuedAt.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }
}
