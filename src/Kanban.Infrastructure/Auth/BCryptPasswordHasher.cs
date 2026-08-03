using System.Security.Cryptography;
using System.Text;
using Kanban.Domain.Ports;
using Kanban.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Kanban.Infrastructure.Auth;

/// <summary>
/// Deriva contraseñas con BCrypt, aplicando antes un HMAC-SHA256 con el pepper configurado.
/// </summary>
public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private readonly HashingOptions _options;

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="BCryptPasswordHasher"/>.
    /// </summary>
    /// <param name="options">Opciones de hashing.</param>
    public BCryptPasswordHasher(IOptions<HashingOptions> options)
    {
        _options = options.Value;
    }

    /// <inheritdoc />
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(ApplyPepper(password), _options.WorkFactor);

    /// <inheritdoc />
    public bool Verify(string password, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(ApplyPepper(password), hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            // Un hash almacenado corrupto o con formato ajeno es un fallo de verificacion,
            // no un error del servidor: devolver false evita filtrar el estado interno.
            return false;
        }
    }

    /// <summary>
    /// Combina la contraseña con el pepper mediante HMAC-SHA256 y devuelve el resultado en Base64.
    /// </summary>
    /// <remarks>
    /// No es adorno criptografico. BCrypt trunca su entrada a 72 bytes y algunas
    /// implementaciones cortan en el primer byte nulo: pasar la contraseña directa dejaria
    /// ambos defectos expuestos, de modo que dos contraseñas que compartan sus primeros 72
    /// bytes autenticarian la misma cuenta. El HMAC produce siempre 44 caracteres ASCII sin
    /// nulos, muy por debajo del limite, e incorpora el pepper de paso.
    /// </remarks>
    /// <param name="password">Contraseña en claro.</param>
    /// <returns>Representacion Base64 del HMAC.</returns>
    private string ApplyPepper(string password)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_options.Pepper));
        var digest = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return Convert.ToBase64String(digest);
    }
}
