namespace Kanban.Application.DTOs;

/// <summary>
/// Detalle de un error de validación (campo específico que falló).
/// </summary>
public class ErrorDetail
{
    public string Field { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
