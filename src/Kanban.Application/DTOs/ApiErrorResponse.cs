namespace Kanban.Application.DTOs;

/// <summary>
/// DTO estándar para respuestas de error (400, 401, 403, 404, 409).
/// Formato: { status, error, message, details? }.
/// </summary>
public class ApiErrorResponse
{
    public int Status { get; set; }

    public string Error { get; set; } = string.Empty; // PascalCase: ValidationError, Unauthorized, NotFound, Forbidden, Conflict

    public string Message { get; set; } = string.Empty; // En español

    public List<ApiErrorDetail>? Details { get; set; } // Presente solo en 400 con múltiples errores
}
