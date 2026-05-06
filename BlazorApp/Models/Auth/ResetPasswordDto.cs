namespace BlazorApp.Models.Auth;

public class ResetPasswordDto
{
    public string Email { get; set; } = "";
    public string ResetCode { get; set; } = "";
    public string NewPassword { get; set; } = "";
    public string ConfirmNewPassword { get; set; } = "";
}