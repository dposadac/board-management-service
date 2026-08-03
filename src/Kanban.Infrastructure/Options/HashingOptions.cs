using System.ComponentModel.DataAnnotations;

namespace Kanban.Infrastructure.Options;

/// <summary>
/// Configuracion del hashing de contraseñas.
/// </summary>
public sealed class HashingOptions
{
    /// <summary>Nombre de la seccion de configuracion.</summary>
    public const string SectionName = "Hashing";

    /// <summary>
    /// Gets or sets el pepper aplicado antes de derivar el hash.
    /// </summary>
    /// <remarks>
    /// ADVERTENCIA: la migracion SeedInitialUsers embebe hashes precomputados con un pepper
    /// concreto. Cambiar este valor despues de sembrar impide autenticarse a los usuarios
    /// precargados; el sintoma es un 401 sistematico con credenciales correctas.
    /// </remarks>
    [Required(ErrorMessage = "Falta el pepper de hashing (HASHING__PEPPER).")]
    [MinLength(16, ErrorMessage = "El pepper debe tener al menos 16 caracteres.")]
    public string Pepper { get; set; } = string.Empty;

    /// <summary>Gets or sets el factor de coste de BCrypt.</summary>
    [Range(4, 16, ErrorMessage = "El work factor de BCrypt debe estar entre 4 y 16.")]
    public int WorkFactor { get; set; } = 12;
}
