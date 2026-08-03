using System.ComponentModel.DataAnnotations;

namespace Kanban.Infrastructure.Options;

/// <summary>
/// Configuracion de acceso a PostgreSQL.
/// </summary>
/// <remarks>
/// Las anotaciones de datos aqui no violan el Articulo 5: esa regla prohibe Data Annotations
/// sobre las entidades de Domain, y esta clase es configuracion de infraestructura, no una
/// entidad persistida.
/// </remarks>
public sealed class PostgresOptions
{
    /// <summary>Nombre de la seccion de configuracion.</summary>
    public const string SectionName = "Postgres";

    /// <summary>Gets or sets la cadena de conexion.</summary>
    [Required(ErrorMessage = "Falta la cadena de conexion a PostgreSQL (POSTGRES__CONNECTIONSTRING).")]
    public string ConnectionString { get; set; } = string.Empty;
}
