using Taskify.Shared;

namespace Taskify.ProjectsService.Models;

/// <summary>
/// Kanban task card entity.
/// </summary>
public class TaskItem
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public KanbanStatus Status { get; set; } = KanbanStatus.ToDo;
    public Guid? AssigneeId { get; set; }
    public User? Assignee { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<Comment> Comments { get; set; } = [];
}
