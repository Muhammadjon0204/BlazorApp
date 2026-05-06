namespace BlazorApp.Models.Students;

public class GetStudentDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Address { get; set; } = "";
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public string Email { get; set; } = "";

    public string FullName => $"{FirstName} {LastName}".Trim();
}