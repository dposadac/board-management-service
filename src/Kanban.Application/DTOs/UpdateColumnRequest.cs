namespace Kanban.Application.DTOs;

/// <summary>
/// Request para actualizar una columna existente (PUT /api/columns/{id}).
/// </summary>
public class UpdateColumnRequest
{
    public string Name { get; set; } = string.Empty;

    public decimal Order { get; set; }

    public Guid ProjectId { get; set; }
}
