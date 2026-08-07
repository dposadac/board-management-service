namespace Kanban.Application.DTOs;

/// <summary>
/// Response paginada para listar columnas (GET /api/columns).
/// </summary>
public class ListColumnsResponse
{
    public int Total { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }

    public List<ColumnResponse> Items { get; set; } = [];
}
