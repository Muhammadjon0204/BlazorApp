namespace MvcApp.Models;

public class LayoutUserViewModel
{
    public string FullName { get; set; } = "Студент";
    public string Email { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "ST";
            if (parts.Length == 1) return parts[0][0].ToString().ToUpper();
            return $"{parts[0][0]}{parts[1][0]}".ToUpper();
        }
    }
}