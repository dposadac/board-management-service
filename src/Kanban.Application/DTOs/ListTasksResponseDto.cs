namespace Kanban.Application.DTOs;

/// <summary>
/// DTO para respuesta de GET /api/tasks (listado paginado).
/// </summary>
public class ListTasksResponseDto
{
    public int Total { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public List<TaskResponseDto> Items { get; set; } = new();
}
