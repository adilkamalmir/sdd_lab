using Taskify.Shared;

namespace Taskify.ProjectsService.Models;

/// <summary>
/// Predefined team member entity.
/// </summary>
public class User
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}

/// <summary>
/// Project workspace entity.
/// </summary>
public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<TaskItem> Tasks { get; set; } = [];
}
