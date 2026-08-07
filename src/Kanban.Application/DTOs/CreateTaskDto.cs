namespace Kanban.Application.DTOs;

/// <summary>
/// DTO para crear una tarea via POST /api/tasks.
/// Validado por CreateTaskValidator con reglas FluentValidation.
/// </summary>
public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid PriorityId { get; set; }

    public Guid AssigneeId { get; set; }

    public Guid ColumnId { get; set; }

    public decimal Order { get; set; }
}
