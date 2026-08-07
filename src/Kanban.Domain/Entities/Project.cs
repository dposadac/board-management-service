namespace Kanban.Domain.Entities;

public sealed class Project
{
    public Project(
        Guid id,
        string name,
        string description,
        DateTimeOffset startDate,
        DateTimeOffset? endDate,
        Guid statusId,
        DateTimeOffset createdAt,
        DateTimeOffset? updatedAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Project id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Project name is required.", nameof(name));
        }

        if (statusId == Guid.Empty)
        {
            throw new ArgumentException("Project status id cannot be empty.", nameof(statusId));
        }

        Id = id;
        Name = name;
        Description = description ?? string.Empty;
        StartDate = startDate;
        EndDate = endDate;
        StatusId = statusId;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    private Project()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public Guid? Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public DateTimeOffset StartDate { get; private set; }

    public DateTimeOffset? EndDate { get; private set; }

    public Guid? StatusId { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? UpdatedAt { get; private set; }

    public Status? Status { get; set; }

    public ICollection<Column>? Columns { get; } = [];

    public ICollection<User>? Users { get; } = [];
}
