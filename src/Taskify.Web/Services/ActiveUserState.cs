using Taskify.Shared;

namespace Taskify.Web.Services;

/// <summary>
/// Holds the currently selected predefined user for the Blazor Server circuit.
/// </summary>
public class ActiveUserState
{
    public UserDto? CurrentUser { get; private set; }
    public event Action? OnChange;

    public void SetUser(UserDto user)
    {
        CurrentUser = user;
        OnChange?.Invoke();
    }
}
