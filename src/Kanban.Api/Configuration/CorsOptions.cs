namespace Kanban.Api.Configuration;

/// <summary>
/// Configuracion de origenes cruzados permitidos.
/// </summary>
public sealed class CorsOptions
{
    /// <summary>Nombre de la seccion de configuracion.</summary>
    public const string SectionName = "Cors";

    /// <summary>Nombre de la politica registrada.</summary>
    public const string PolicyName = "FlowBoardCors";

    /// <summary>
    /// Gets or sets los origenes permitidos fuera de Development.
    /// </summary>
    /// <remarks>
    /// Una lista vacia fuera de Development impide el arranque: el modo de fallo habitual de
    /// esta configuracion es degradar en silencio a permisivo en produccion (FR-023b).
    /// </remarks>
    public string[] AllowedOrigins { get; set; } = [];
}
