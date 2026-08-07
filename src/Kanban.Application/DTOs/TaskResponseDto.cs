namespace Kanban.Application.DTOs;

/// <summary>
/// DTO para respuestas de tarea (201 Created, 200 OK, items de GET).
/// Generado por use cases, serializado a JSON por Controllers.
/// </summary>
public class TaskResponseDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid PriorityId { get; set; }

    public Guid AssigneeId { get; set; }

    public Guid ColumnId { get; set; }

    public decimal Order { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
