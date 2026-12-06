namespace Taskify.Shared;

/// <summary>
/// Shared constants and contracts across Taskify microservices and Blazor Web.
/// </summary>
public static class TaskifyConstants
{
    public const string ActiveUserHeader = "X-Taskify-User-Id";
}

public enum UserRole
{
    ProductManager = 1,
    Engineer = 2
}

public enum KanbanStatus
{
    ToDo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3
}

public record UserDto(Guid Id, string DisplayName, UserRole Role);

public record ProjectDto(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);

public record CreateProjectRequest(string Name, string? Description);

public record TaskDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    KanbanStatus Status,
    Guid? AssigneeId,
    string? AssigneeName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public record CreateTaskRequest(string Title, string? Description, Guid? AssigneeId);

public record UpdateTaskStatusRequest(KanbanStatus Status);

public record UpdateTaskAssigneeRequest(Guid? AssigneeId);

public record CommentDto(
    Guid Id,
    Guid TaskId,
    Guid AuthorId,
    string AuthorName,
    string Body,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public record CreateCommentRequest(string Body);

public record UpdateCommentRequest(string Body);

public record NotificationDto(
    Guid Id,
    Guid RecipientUserId,
    Guid ActorUserId,
    string EventType,
    string Message,
    Guid ProjectId,
    Guid TaskId,
    bool IsRead,
    DateTimeOffset CreatedAt);

public record PublishNotificationRequest(
    Guid RecipientUserId,
    Guid ActorUserId,
    string EventType,
    string Message,
    Guid ProjectId,
    Guid TaskId);
