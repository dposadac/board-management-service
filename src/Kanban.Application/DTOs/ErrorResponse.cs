namespace Kanban.Application.DTOs;

/// <summary>
/// Respuesta de error estándar para todos los endpoints.
/// Sigue el formato: status, error, message (español), details (opcional).
/// </summary>
public class ErrorResponse
{
    public int Status { get; set; }

    public string Error { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public List<ErrorDetail>? Details { get; set; }
}
