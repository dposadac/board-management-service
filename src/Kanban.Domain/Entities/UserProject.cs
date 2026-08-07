namespace Kanban.Domain.Entities;

public sealed class UserProject
{
    public UserProject(Guid userId, Guid projectId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User id cannot be empty.", nameof(userId));
        }

        if (projectId == Guid.Empty)
        {
            throw new ArgumentException("Project id cannot be empty.", nameof(projectId));
        }

        UserId = userId;
        ProjectId = projectId;
    }

    private UserProject()
    {
    }

    public Guid UserId { get; private set; }

    public Guid ProjectId { get; private set; }

    public User? User { get; set; }

    public Project? Project { get; set; }
}
