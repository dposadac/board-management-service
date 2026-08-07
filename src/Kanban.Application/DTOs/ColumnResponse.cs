namespace Kanban.Application.DTOs;

/// <summary>
/// Response estándar para una columna (POST/GET/PUT /api/columns).
/// </summary>
public class ColumnResponse
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Order { get; set; }

    public Guid ProjectId { get; set; }

    public DateTime CreatedAt { get; set; }
}
