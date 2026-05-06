using Microsoft.AspNetCore.Http;

namespace Application.DTOs.StudentDTOs;

public class UpdateStudentDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; } 
    public string? Address { get; set; } 
    public string? Bio { get; set; }
    public IFormFile? AvatarUrl { get; set; }
}