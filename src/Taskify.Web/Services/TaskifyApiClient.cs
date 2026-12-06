using System.Net.Http.Json;
using Taskify.Shared;

namespace Taskify.Web.Services;

/// <summary>
/// Typed HTTP client for communicating with Taskify.ProjectsService.
/// </summary>
public class TaskifyApiClient(HttpClient http, ActiveUserState userState)
{
    private HttpRequestMessage CreateRequest(HttpMethod method, string url, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        if (userState.CurrentUser is not null)
        {
            req.Headers.Add(TaskifyConstants.ActiveUserHeader, userState.CurrentUser.Id.ToString());
        }
        if (body is not null)
        {
            req.Content = JsonContent.Create(body);
        }
        return req;
    }

    public Task<List<UserDto>?> GetUsersAsync() => http.GetFromJsonAsync<List<UserDto>>("/api/users");
    public Task<List<ProjectDto>?> GetProjectsAsync() => http.GetFromJsonAsync<List<ProjectDto>>("/api/projects");
    public Task<List<TaskDto>?> GetTasksAsync(Guid projectId) => http.GetFromJsonAsync<List<TaskDto>>($"/api/projects/{projectId}/tasks");
    public Task<List<CommentDto>?> GetCommentsAsync(Guid taskId) => http.GetFromJsonAsync<List<CommentDto>>($"/api/tasks/{taskId}/comments");

    public async Task<HttpResponseMessage> CreateProjectAsync(CreateProjectRequest request) =>
        await http.SendAsync(CreateRequest(HttpMethod.Post, "/api/projects", request));

    public async Task<HttpResponseMessage> CreateTaskAsync(Guid projectId, CreateTaskRequest request) =>
        await http.SendAsync(CreateRequest(HttpMethod.Post, $"/api/projects/{projectId}/tasks", request));

    public async Task<HttpResponseMessage> UpdateTaskStatusAsync(Guid taskId, KanbanStatus status) =>
        await http.SendAsync(CreateRequest(HttpMethod.Patch, $"/api/tasks/{taskId}/status", new UpdateTaskStatusRequest(status)));

    public async Task<HttpResponseMessage> UpdateTaskAssigneeAsync(Guid taskId, Guid? assigneeId) =>
        await http.SendAsync(CreateRequest(HttpMethod.Patch, $"/api/tasks/{taskId}/assignee", new UpdateTaskAssigneeRequest(assigneeId)));

    public async Task<HttpResponseMessage> AddCommentAsync(Guid taskId, string body) =>
        await http.SendAsync(CreateRequest(HttpMethod.Post, $"/api/tasks/{taskId}/comments", new CreateCommentRequest(body)));

    public async Task<HttpResponseMessage> UpdateCommentAsync(Guid commentId, string body) =>
        await http.SendAsync(CreateRequest(HttpMethod.Put, $"/api/comments/{commentId}", new UpdateCommentRequest(body)));

    public async Task<HttpResponseMessage> DeleteCommentAsync(Guid commentId) =>
        await http.SendAsync(CreateRequest(HttpMethod.Delete, $"/api/comments/{commentId}"));
}
