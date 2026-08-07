namespace Kanban.Domain.Entities;

public sealed class Column
{
    public Column(
        Guid id,
        string name,
        int order,
        Guid projectId,
        DateTimeOffset createdAt,
        DateTimeOffset? updatedAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Column id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Column name is required.", nameof(name));
        }

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Column project id cannot be empty.", nameof(projectId));
        }

        Id = id;
        Name = name;
        Order = order;
        ProjectId = projectId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    private Column()
    {
        Name = string.Empty;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public int Order { get; private set; }

    public Guid ProjectId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public Project? Project { get; set; }

    public ICollection<ColumnTask> Tasks { get; } = [];
}
