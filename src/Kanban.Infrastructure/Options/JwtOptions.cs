using System.ComponentModel.DataAnnotations;

namespace Kanban.Infrastructure.Options;

/// <summary>
/// Configuracion de emision y validacion de tokens de acceso.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>Nombre de la seccion de configuracion.</summary>
    public const string SectionName = "Jwt";

    /// <summary>
    /// Gets or sets la clave de firma simetrica.
    /// </summary>
    /// <remarks>
    /// El minimo de 32 caracteres no es arbitrario: HS256 exige una clave de 256 bits. Con una
    /// clave mas corta la libreria falla en la primera peticion, no al arrancar, que es
    /// justo lo que FR-009 quiere evitar.
    /// </remarks>
    [Required(ErrorMessage = "Falta el secreto de firma JWT (JWT__SECRET).")]
    [MinLength(32, ErrorMessage = "El secreto JWT debe tener al menos 32 caracteres para firmar con HS256.")]
    public string Secret { get; set; } = string.Empty;

    /// <summary>Gets or sets el emisor de los tokens.</summary>
    [Required(ErrorMessage = "Falta el emisor JWT (JWT__ISSUER).")]
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Gets or sets la audiencia de los tokens.</summary>
    [Required(ErrorMessage = "Falta la audiencia JWT (JWT__AUDIENCE).")]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Gets or sets la vigencia del token en minutos. 480 = 8 horas (FR-016).</summary>
    [Range(1, 1440, ErrorMessage = "La vigencia del token debe estar entre 1 y 1440 minutos.")]
    public int ExpiryMinutes { get; set; } = 480;
}
