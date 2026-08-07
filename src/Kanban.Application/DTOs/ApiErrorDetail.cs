namespace Kanban.Application.DTOs;

/// <summary>
/// Detalle de error de validación (solo en 400 con campo específico).
/// </summary>
public class ApiErrorDetail
{
    public string Field { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty; // En español
}
