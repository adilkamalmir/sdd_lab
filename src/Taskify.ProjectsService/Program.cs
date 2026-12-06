using FluentValidation;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Endpoints;
using Taskify.ProjectsService.Services;
using Taskify.ProjectsService.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<ProjectsDbContext>("taskify_projects");
builder.Services.AddValidatorsFromAssemblyContaining<CreateProjectRequestValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient<NotificationPublisher>(client =>
{
    client.BaseAddress = new Uri("https+http://notifications-service");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProjectsDbContext>();
    await db.Database.EnsureCreatedAsync();
    await SeedData.EnsureSeededAsync(db);
}

app.UseExceptionHandler();
app.MapDefaultEndpoints();
app.MapProjectEndpoints();
app.MapTaskEndpoints();
app.MapCommentEndpoints();

app.Run();
