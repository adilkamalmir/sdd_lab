using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Middleware;
using Taskify.ProjectsService.Models;
using Taskify.Shared;

namespace Taskify.ProjectsService.Endpoints;

/// <summary>
/// Minimal API endpoints for predefined users and projects.
/// </summary>
public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this WebApplication app)
    {
        app.MapGet("/api/users", async (ProjectsDbContext db) =>
            Results.Ok(await db.Users.AsNoTracking()
                .OrderBy(u => u.Role)
                .ThenBy(u => u.DisplayName)
                .Select(u => new UserDto(u.Id, u.DisplayName, u.Role))
                .ToListAsync()));

        app.MapGet("/api/projects", async (ProjectsDbContext db) =>
            Results.Ok(await db.Projects.AsNoTracking()
                .OrderBy(p => p.CreatedAt)
                .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.CreatedAt))
                .ToListAsync()));

        app.MapPost("/api/projects", async (HttpRequest req, CreateProjectRequest request, IValidator<CreateProjectRequest> validator, ProjectsDbContext db) =>
        {
            var (_, error) = await ActiveUserResolver.ResolveAsync(req, db);
            if (error is not null) return error;

            var validation = await validator.ValidateAsync(request);
            if (!validation.IsValid) return Results.ValidationProblem(validation.ToDictionary());

            var project = new Project
            {
                Id = Guid.NewGuid(),
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            };

            db.Projects.Add(project);
            await db.SaveChangesAsync();

            return Results.Created($"/api/projects/{project.Id}", new ProjectDto(project.Id, project.Name, project.Description, project.CreatedAt));
        });
    }
}
