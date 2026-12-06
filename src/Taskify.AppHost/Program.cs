var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var projectsDb = postgres.AddDatabase("taskify-projects");
var notificationsDb = postgres.AddDatabase("taskify-notifications");

var notificationsService = builder.AddProject<Projects.Taskify_NotificationsService>("notifications-service")
    .WithReference(notificationsDb)
    .WaitFor(notificationsDb);

var projectsService = builder.AddProject<Projects.Taskify_ProjectsService>("projects-service")
    .WithReference(projectsDb)
    .WithReference(notificationsService)
    .WaitFor(projectsDb);

builder.AddProject<Projects.Taskify_Web>("taskify-web")
    .WithExternalHttpEndpoints()
    .WithReference(projectsService)
    .WithReference(notificationsService)
    .WaitFor(projectsService)
    .WaitFor(notificationsService);

builder.Build().Run();
