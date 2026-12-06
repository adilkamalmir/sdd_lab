using System.Net.Http.Json;
using Taskify.Shared;

namespace Taskify.ProjectsService.Services;

/// <summary>
/// Publishes domain events to Taskify.NotificationsService.
/// </summary>
public class NotificationPublisher(HttpClient httpClient, ILogger<NotificationPublisher> logger)
{
    public async Task PublishAsync(PublishNotificationRequest request, CancellationToken ct = default)
    {
        try
        {
            var response = await httpClient.PostAsJsonAsync("/api/notifications", request, ct);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Notification service returned {StatusCode}", response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to publish notification event {EventType}", request.EventType);
        }
    }
}
