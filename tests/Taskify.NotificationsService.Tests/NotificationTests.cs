using Microsoft.EntityFrameworkCore;
using Taskify.NotificationsService.Data;

namespace Taskify.NotificationsService.Tests;

public class NotificationTests
{
    private static NotificationsDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<NotificationsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new NotificationsDbContext(options);
    }

    [Fact]
    public async Task NotificationsDbContext_PersistsAndMarksRead()
    {
        await using var db = CreateDb();
        var entity = new NotificationEntity
        {
            Id = Guid.NewGuid(),
            RecipientUserId = Guid.NewGuid(),
            ActorUserId = Guid.NewGuid(),
            EventType = "TaskMoved",
            Message = "Task moved to In Progress",
            ProjectId = Guid.NewGuid(),
            TaskId = Guid.NewGuid(),
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Notifications.Add(entity);
        await db.SaveChangesAsync();

        var saved = await db.Notifications.FirstOrDefaultAsync(n => n.Id == entity.Id);
        Assert.NotNull(saved);
        Assert.False(saved!.IsRead);

        saved.IsRead = true;
        await db.SaveChangesAsync();

        var updated = await db.Notifications.FirstAsync(n => n.Id == entity.Id);
        Assert.True(updated.IsRead);
    }
}
