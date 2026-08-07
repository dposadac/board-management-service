namespace Kanban.Domain.Entities;

public sealed class ColumnTask
{
    public ColumnTask(
        Guid id,
        string title,
        string description,
        Guid priorityId,
        Guid userId,
        Guid columnId,
        decimal order,
        DateTimeOffset createdAt,
        DateTimeOffset? updatedAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Task id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title is required.", nameof(title));
        }

        if (priorityId == Guid.Empty)
        {
            throw new ArgumentException("Task priority id cannot be empty.", nameof(priorityId));
        }

        if (userId == Guid.Empty)
        {
            throw new ArgumentException("Task user id cannot be empty.", nameof(userId));
        }

        if (columnId == Guid.Empty)
        {
            throw new ArgumentException("Task column id cannot be empty.", nameof(columnId));
        }

        Id = id;
        Title = title;
        Description = description ?? string.Empty;
        PriorityId = priorityId;
        UserId = userId;
        ColumnId = columnId;
        Order = order;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    private ColumnTask()
    {
        Title = string.Empty;
        Description = string.Empty;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public Guid PriorityId { get; private set; }

    public Guid UserId { get; private set; }

    public Guid ColumnId { get; private set; }

    public decimal Order { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public Priority? Priority { get; set; }

    public User? User { get; set; }

    public Column? Column { get; set; }
}
