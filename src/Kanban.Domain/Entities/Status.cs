namespace Kanban.Domain.Entities;

public sealed class Status
{
    public Status(Guid id, string name, string description)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Status id cannot be empty.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Status name is required.", nameof(name));
        }

        Id = id;
        Name = name;
        Description = description ?? string.Empty;
    }

    private Status()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Description { get; private set; }

    public ICollection<Project> Projects { get; } = [];
}
