using Microsoft.EntityFrameworkCore;
using Taskify.ProjectsService.Data;
using Taskify.ProjectsService.Models;
using Taskify.Shared;

namespace Taskify.ProjectsService.Middleware;

/// <summary>
/// Resolves and validates the active predefined user from the X-Taskify-User-Id header.
/// </summary>
public static class ActiveUserResolver
{
    public static async Task<(User? User, IResult? Error)> ResolveAsync(HttpRequest request, ProjectsDbContext db)
    {
        if (!request.Headers.TryGetValue(TaskifyConstants.ActiveUserHeader, out var raw) || !Guid.TryParse(raw, out var userId))
        {
            return (null, Results.Problem("Missing or invalid X-Taskify-User-Id header.", statusCode: StatusCodes.Status400BadRequest));
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            return (null, Results.Problem("Unknown predefined user.", statusCode: StatusCodes.Status401Unauthorized));
        }

        return (user, null);
    }
}
