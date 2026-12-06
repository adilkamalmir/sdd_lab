using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Middleware;
using Taskify.ProjectsService.Models;
using Taskify.ProjectsService.Services;
using Taskify.Shared;

namespace Taskify.ProjectsService.Endpoints;

/// <summary>
/// Minimal API endpoints for task comments with author/PM edit and delete permissions.
/// </summary>
public static class CommentEndpoints
{
    public static void MapCommentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/tasks/{taskId:guid}/comments", async (Guid taskId, ProjectsDbContext db) =>
        {
            if (!await db.Tasks.AnyAsync(t => t.Id == taskId)) return Results.NotFound();

            var comments = await db.Comments.AsNoTracking()
                .Include(c => c.Author)
                .Where(c => c.TaskId == taskId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentDto(c.Id, c.TaskId, c.AuthorId, c.Author!.DisplayName, c.Body, c.CreatedAt, c.UpdatedAt))
                .ToListAsync();

            return Results.Ok(comments);
        });

        app.MapPost("/api/tasks/{taskId:guid}/comments", async (Guid taskId, HttpRequest req, CreateCommentRequest request, IValidator<CreateCommentRequest> validator, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == taskId);
            if (task is null) return Results.NotFound();

            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                TaskId = taskId,
                AuthorId = user!.Id,
                Body = request.Body.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            db.Comments.Add(comment);
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                task.AssigneeId ?? user.Id, user.Id, "CommentAdded", $"{user.DisplayName} commented on '{task.Title}'.", task.ProjectId, task.Id));

            return Results.Created($"/api/comments/{comment.Id}", new CommentDto(comment.Id, comment.TaskId, comment.AuthorId, user.DisplayName, comment.Body, comment.CreatedAt, comment.UpdatedAt));
        });

        app.MapPut("/api/comments/{commentId:guid}", async (Guid commentId, HttpRequest req, UpdateCommentRequest request, IValidator<UpdateCommentRequest> validator, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var comment = await db.Comments.Include(c => c.Author).Include(c => c.Task).FirstOrDefaultAsync(c => c.Id == commentId);
            if (comment is null) return Results.NotFound();

            if (comment.AuthorId != user!.Id && user.Role != UserRole.ProductManager)
            {
                return Results.Problem("Only the comment author or Product Manager can edit this comment.", statusCode: StatusCodes.Status403Forbidden);
            }

            comment.Body = request.Body.Trim();
            comment.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                comment.Task!.AssigneeId ?? user.Id, user.Id, "CommentUpdated", $"{user.DisplayName} updated a comment.", comment.Task.ProjectId, comment.TaskId));

            return Results.Ok(new CommentDto(comment.Id, comment.TaskId, comment.AuthorId, comment.Author!.DisplayName, comment.Body, comment.CreatedAt, comment.UpdatedAt));
        });

        app.MapDelete("/api/comments/{commentId:guid}", async (Guid commentId, HttpRequest req, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var comment = await db.Comments.Include(c => c.Task).FirstOrDefaultAsync(c => c.Id == commentId);
            if (comment is null) return Results.NotFound();

            if (comment.AuthorId != user!.Id && user.Role != UserRole.ProductManager)
            {
                return Results.Problem("Only the comment author or Product Manager can delete this comment.", statusCode: StatusCodes.Status403Forbidden);
            }

            var projectId = comment.Task!.ProjectId;
            var taskId = comment.TaskId;
            db.Comments.Remove(comment);
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                user.Id, user.Id, "CommentDeleted", $"{user.DisplayName} deleted a comment.", projectId, taskId));

            return Results.NoContent();
        });
    }
}
