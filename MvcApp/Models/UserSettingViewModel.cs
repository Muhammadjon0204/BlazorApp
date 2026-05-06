namespace MvcApp.Models;

public class UserSettingViewModel
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }

    public string Email { get; set; }
    
    public string? OldPassword { get; set; }
    public string? NewPassword { get; set; }
    public string? ConfirmPassword { get; set; }
}