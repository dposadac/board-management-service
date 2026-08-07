namespace Kanban.Application.DTOs;

/// <summary>
/// Request para crear una nueva columna (POST /api/columns).
/// </summary>
public class CreateColumnRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Order { get; set; }

    public Guid ProjectId { get; set; }
}
