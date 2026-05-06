using BlazorApp.Models.Students;

namespace BlazorApp.ApiServices.Students;

public class ProfileStateService
{
    public GetStudentDto? CurrentProfile { get; private set; }

    public event Action? OnChange;

    public void SetProfile(GetStudentDto profile)
    {
        CurrentProfile = profile;
        NotifyStateChanged();
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
}