using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Middleware;
using Taskify.ProjectsService.Models;
using Taskify.ProjectsService.Services;
using Taskify.Shared;

namespace Taskify.ProjectsService.Endpoints;

/// <summary>
/// Minimal API endpoints for Kanban tasks, status transitions, and user assignment.
/// </summary>
public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        app.MapGet("/api/projects/{projectId:guid}/tasks", async (Guid projectId, ProjectsDbContext db) =>
        {
            var exists = await db.Projects.AnyAsync(p => p.Id == projectId);
            if (!exists) return Results.NotFound();

            var tasks = await db.Tasks.AsNoTracking()
                .Include(t => t.Assignee)
                .Where(t => t.ProjectId == projectId)
                .OrderBy(t => t.CreatedAt)
                .Select(t => new TaskDto(t.Id, t.ProjectId, t.Title, t.Description, t.Status, t.AssigneeId, t.Assignee != null ? t.Assignee.DisplayName : null, t.CreatedAt, t.UpdatedAt))
                .ToListAsync();

            return Results.Ok(tasks);
        });

        app.MapPost("/api/projects/{projectId:guid}/tasks", async (Guid projectId, HttpRequest req, CreateTaskRequest request, IValidator<CreateTaskRequest> validator, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            if (!await db.Projects.AnyAsync(p => p.Id == projectId)) return Results.NotFound();

            User? assignee = null;
            if (request.AssigneeId.HasValue)
            {
                assignee = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.AssigneeId.Value);
                if (assignee is null) return Results.Problem("Invalid assignee user ID.", statusCode: 400);
            }

            var now = DateTimeOffset.UtcNow;
            var task = new TaskItem
            {
                Id = Guid.NewGuid(),
                ProjectId = projectId,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Status = KanbanStatus.ToDo,
                AssigneeId = request.AssigneeId,
                CreatedAt = now,
                UpdatedAt = now
            };

            db.Tasks.Add(task);
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                task.AssigneeId ?? user!.Id, user!.Id, "TaskCreated", $"Task '{task.Title}' created.", projectId, task.Id));

            return Results.Created($"/api/tasks/{task.Id}", new TaskDto(task.Id, task.ProjectId, task.Title, task.Description, task.Status, task.AssigneeId, assignee?.DisplayName, task.CreatedAt, task.UpdatedAt));
        });

        app.MapPatch("/api/tasks/{taskId:guid}/status", async (Guid taskId, HttpRequest req, UpdateTaskStatusRequest request, IValidator<UpdateTaskStatusRequest> validator, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var task = await db.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == taskId);
            if (task is null) return Results.NotFound();

            // Backward move requires ProductManager role
            if (request.Status < task.Status && user!.Role != UserRole.ProductManager)
            {
                return Results.Problem("Only a Product Manager can move a task backward to an earlier column.", statusCode: StatusCodes.Status403Forbidden);
            }

            task.Status = request.Status;
            task.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                task.AssigneeId ?? user!.Id, user!.Id, "TaskMoved", $"Task '{task.Title}' moved to {task.Status}.", task.ProjectId, task.Id));

            return Results.Ok(new TaskDto(task.Id, task.ProjectId, task.Title, task.Description, task.Status, task.AssigneeId, task.Assignee?.DisplayName, task.CreatedAt, task.UpdatedAt));
        });

        app.MapPatch("/api/tasks/{taskId:guid}/assignee", async (Guid taskId, HttpRequest req, UpdateTaskAssigneeRequest request, ProjectsDbContext db, NotificationPublisher notifications) =>
        {
            var (user, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var task = await db.Tasks.Include(t => t.Assignee).FirstOrDefaultAsync(t => t.Id == taskId);
            if (task is null) return Results.NotFound();

            // Reassigning or unassigning an existing task requires ProductManager or current assignee
            if (task.AssigneeId.HasValue && user!.Role != UserRole.ProductManager && task.AssigneeId != user.Id)
            {
                return Results.Problem("Only the Product Manager or current assignee can reassign or unassign this task.", statusCode: StatusCodes.Status403Forbidden);
            }

            User? newAssignee = null;
            if (request.AssigneeId.HasValue)
            {
                newAssignee = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.AssigneeId.Value);
                if (newAssignee is null) return Results.Problem("Invalid assignee user ID.", statusCode: 400);
            }

            task.AssigneeId = request.AssigneeId;
            task.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync();

            await notifications.PublishAsync(new PublishNotificationRequest(
                task.AssigneeId ?? user!.Id, user!.Id, "TaskAssigned", $"Task '{task.Title}' assigned to {newAssignee?.DisplayName ?? "Unassigned"}.", task.ProjectId, task.Id));

            return Results.Ok(new TaskDto(task.Id, task.ProjectId, task.Title, task.Description, task.Status, task.AssigneeId, newAssignee?.DisplayName, task.CreatedAt, task.UpdatedAt));
        });
    }
}
