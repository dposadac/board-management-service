namespace Kanban.Application.DTOs;

/// <summary>
/// DTO para parámetros de consulta de GET /api/tasks.
/// Todos los campos son opcionales; ausentes = no filtrar por ese campo.
/// </summary>
public class TaskFilterDto
{
    public string? Title { get; set; }

    public Guid? PriorityId { get; set; }

    public Guid? AssigneeId { get; set; }

    public Guid? ColumnId { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}
