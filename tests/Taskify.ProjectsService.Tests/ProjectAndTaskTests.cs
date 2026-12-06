using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Middleware;
using Taskify.ProjectsService.Models;
using Taskify.ProjectsService.Validators;
using Taskify.Shared;

namespace Taskify.ProjectsService.Tests;

public class ProjectAndTaskTests
{
    private static ProjectsDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<ProjectsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ProjectsDbContext(options);
    }

    [Fact]
    public async Task EnsureSeededAsync_PopulatesFiveUsersAndThreeProjects()
    {
        await using var db = CreateDb();
        await SeedData.EnsureSeededAsync(db);

        Assert.Equal(5, await db.Users.CountAsync());
        Assert.Equal(3, await db.Projects.CountAsync());
        Assert.Equal(1, await db.Users.CountAsync(u => u.Role == UserRole.ProductManager));
        Assert.Equal(4, await db.Users.CountAsync(u => u.Role == UserRole.Engineer));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Valid Project", true)]
    public void CreateProjectRequestValidator_ValidatesName(string name, bool expectedValid)
    {
        var validator = new CreateProjectRequestValidator();
        var result = validator.Validate(new CreateProjectRequest(name, "desc"));
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Implement Kanban board", true)]
    public void CreateTaskRequestValidator_ValidatesTitle(string title, bool expectedValid)
    {
        var validator = new CreateTaskRequestValidator();
        var result = validator.Validate(new CreateTaskRequest(title, null, null));
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Looks good!", true)]
    public void CreateCommentRequestValidator_ValidatesBody(string body, bool expectedValid)
    {
        var validator = new CreateCommentRequestValidator();
        var result = validator.Validate(new CreateCommentRequest(body));
        Assert.Equal(expectedValid, result.IsValid);
    }

    [Fact]
    public async Task ActiveUserResolver_ReturnsErrorWhenHeaderMissing()
    {
        await using var db = CreateDb();
        var ctx = new DefaultHttpContext();

        var (user, error) = await ActiveUserResolver.ResolveAsync(ctx.Request, db);

        Assert.Null(user);
        Assert.NotNull(error);
    }

    [Fact]
    public async Task ActiveUserResolver_ResolvesSeededUser()
    {
        await using var db = CreateDb();
        await SeedData.EnsureSeededAsync(db);

        var ctx = new DefaultHttpContext();
        ctx.Request.Headers[TaskifyConstants.ActiveUserHeader] = SeedData.PmId.ToString();

        var (user, error) = await ActiveUserResolver.ResolveAsync(ctx.Request, db);

        Assert.Null(error);
        Assert.NotNull(user);
        Assert.Equal(UserRole.ProductManager, user!.Role);
    }

    [Fact]
    public async Task ProjectsDbContext_PersistsNewProject()
    {
        await using var db = CreateDb();
        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = "New Test Project",
            Description = "Created in unit test",
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Projects.Add(project);
        await db.SaveChangesAsync();

        var saved = await db.Projects.FirstOrDefaultAsync(p => p.Id == project.Id);
        Assert.NotNull(saved);
        Assert.Equal("New Test Project", saved!.Name);
    }
}
