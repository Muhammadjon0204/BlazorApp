using Microsoft.AspNetCore.Http;

namespace BlazorApp.Models.Students;

public class UpdateStudentDto
{ 
    public string? Address { get; set; }
    public string? Bio { get; set; }
}