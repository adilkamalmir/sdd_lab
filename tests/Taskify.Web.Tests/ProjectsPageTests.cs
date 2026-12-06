using System.Net;
using System.Net.Http.Json;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Taskify.Shared;
using Taskify.Web.Components.Pages;
using Taskify.Web.Services;

namespace Taskify.Web.Tests;

public class ProjectsPageTests : TestContext
{
    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(handler(request));
    }

    [Fact]
    public void ProjectsPage_RendersUsersAndCreatesProject()
    {
        var pmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var users = new List<UserDto>
        {
            new(pmId, "Alice (PM)", UserRole.ProductManager),
            new(Guid.NewGuid(), "Bob (Eng)", UserRole.Engineer)
        };
        var projects = new List<ProjectDto>
        {
            new(Guid.NewGuid(), "Sample Project", "Initial", DateTimeOffset.UtcNow)
        };

        string? capturedUserHeader = null;
        var handler = new StubHttpMessageHandler(req =>
        {
            if (req.Method == HttpMethod.Get && req.RequestUri!.AbsolutePath == "/api/users")
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(users) };

            if (req.Method == HttpMethod.Get && req.RequestUri!.AbsolutePath == "/api/projects")
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(projects) };

            if (req.Method == HttpMethod.Post && req.RequestUri!.AbsolutePath == "/api/projects")
            {
                if (req.Headers.TryGetValues(TaskifyConstants.ActiveUserHeader, out var vals))
                    capturedUserHeader = vals.FirstOrDefault();

                var created = new ProjectDto(Guid.NewGuid(), "Created From UI", "UI test", DateTimeOffset.UtcNow);
                projects.Add(created);
                return new HttpResponseMessage(HttpStatusCode.Created) { Content = JsonContent.Create(created) };
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });

        var userState = new ActiveUserState();
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost") };
        Services.AddSingleton(userState);
        Services.AddSingleton(new TaskifyApiClient(http, userState));

        var cut = RenderComponent<Projects>();

        cut.WaitForAssertion(() => Assert.Contains("Sample Project", cut.Markup));

        cut.FindAll("input")[0].Change("Created From UI");
        cut.FindAll("input")[1].Change("UI test");
        cut.Find("button").Click();

        cut.WaitForAssertion(() => Assert.Contains("Created From UI", cut.Markup));
        Assert.Equal(pmId.ToString(), capturedUserHeader);
    }
}
