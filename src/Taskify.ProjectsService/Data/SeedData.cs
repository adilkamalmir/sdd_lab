using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Models;
using Taskify.Shared;

namespace Taskify.ProjectsService.Data;

/// <summary>
/// Seeds the 5 predefined users and 3 sample projects with initial Kanban tasks.
/// </summary>
public static class SeedData
{
    public static readonly Guid PmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid Eng1Id = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid Eng2Id = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid Eng3Id = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid Eng4Id = Guid.Parse("55555555-5555-5555-5555-555555555555");

    public static async Task EnsureSeededAsync(ProjectsDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var now = DateTimeOffset.UtcNow;

        db.Users.AddRange(
            new User { Id = PmId, DisplayName = "Alice (PM)", Role = UserRole.ProductManager },
            new User { Id = Eng1Id, DisplayName = "Bob (Eng)", Role = UserRole.Engineer },
            new User { Id = Eng2Id, DisplayName = "Charlie (Eng)", Role = UserRole.Engineer },
            new User { Id = Eng3Id, DisplayName = "Diana (Eng)", Role = UserRole.Engineer },
            new User { Id = Eng4Id, DisplayName = "Evan (Eng)", Role = UserRole.Engineer }
        );

        var p1 = new Project { Id = Guid.NewGuid(), Name = "Taskify Platform", Description = "Core Kanban board and Aspire services", CreatedAt = now };
        var p2 = new Project { Id = Guid.NewGuid(), Name = "Mobile Companion", Description = "iOS/Android sync exploration", CreatedAt = now };
        var p3 = new Project { Id = Guid.NewGuid(), Name = "Observability & SRE", Description = "OpenTelemetry dashboards and alerts", CreatedAt = now };

        db.Projects.AddRange(p1, p2, p3);

        db.Tasks.AddRange(
            new TaskItem { Id = Guid.NewGuid(), ProjectId = p1.Id, Title = "Design Kanban UI", Status = KanbanStatus.Done, AssigneeId = Eng1Id, CreatedAt = now, UpdatedAt = now },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = p1.Id, Title = "Implement SignalR Hub", Status = KanbanStatus.InProgress, AssigneeId = Eng2Id, CreatedAt = now, UpdatedAt = now },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = p1.Id, Title = "Add Role Guardrails", Status = KanbanStatus.InReview, AssigneeId = PmId, CreatedAt = now, UpdatedAt = now },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = p2.Id, Title = "Draft API Contract", Status = KanbanStatus.ToDo, AssigneeId = Eng3Id, CreatedAt = now, UpdatedAt = now },
            new TaskItem { Id = Guid.NewGuid(), ProjectId = p3.Id, Title = "Configure OTLP Exporter", Status = KanbanStatus.ToDo, AssigneeId = Eng4Id, CreatedAt = now, UpdatedAt = now }
        );

        await db.SaveChangesAsync();
    }
}
