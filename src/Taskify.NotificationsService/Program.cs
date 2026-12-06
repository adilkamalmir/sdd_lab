using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Taskify.NotificationsService.Data;
using Taskify.NotificationsService.Hubs;
using Taskify.Shared;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<NotificationsDbContext>("taskify_notifications");
builder.Services.AddSignalR();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationsDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.MapHub<NotificationHub>("/hubs/notifications");

app.MapGet("/api/notifications", async (HttpRequest req, NotificationsDbContext db) =>
{
    if (!req.Headers.TryGetValue(TaskifyConstants.ActiveUserHeader, out var raw) || !Guid.TryParse(raw, out var userId))
        return Results.Problem("Missing or invalid X-Taskify-User-Id header.", statusCode: 400);

    var items = await db.Notifications
        .Where(n => n.RecipientUserId == userId)
        .OrderByDescending(n => n.CreatedAt)
        .Take(50)
        .Select(n => new NotificationDto(n.Id, n.RecipientUserId, n.ActorUserId, n.EventType, n.Message, n.ProjectId, n.TaskId, n.IsRead, n.CreatedAt))
        .ToListAsync();

    return Results.Ok(items);
});

app.MapPost("/api/notifications", async (PublishNotificationRequest request, NotificationsDbContext db, IHubContext<NotificationHub> hub) =>
{
    if (string.IsNullOrWhiteSpace(request.EventType) || string.IsNullOrWhiteSpace(request.Message))
        return Results.Problem("EventType and Message are required.", statusCode: 400);

    var entity = new NotificationEntity
    {
        Id = Guid.NewGuid(),
        RecipientUserId = request.RecipientUserId,
        ActorUserId = request.ActorUserId,
        EventType = request.EventType.Trim(),
        Message = request.Message.Trim(),
        ProjectId = request.ProjectId,
        TaskId = request.TaskId,
        IsRead = false,
        CreatedAt = DateTimeOffset.UtcNow
    };

    db.Notifications.Add(entity);
    await db.SaveChangesAsync();

    await hub.Clients.All.SendAsync("BoardUpdated", new { request.ProjectId, request.TaskId, request.EventType });
    return Results.Accepted($"/api/notifications/{entity.Id}");
});

app.MapPatch("/api/notifications/{notificationId:guid}/read", async (Guid notificationId, HttpRequest req, NotificationsDbContext db) =>
{
    if (!req.Headers.TryGetValue(TaskifyConstants.ActiveUserHeader, out var raw) || !Guid.TryParse(raw, out var userId))
        return Results.Problem("Missing or invalid X-Taskify-User-Id header.", statusCode: 400);

    var entity = await db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId && n.RecipientUserId == userId);
    if (entity is null) return Results.NotFound();

    entity.IsRead = true;
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();
