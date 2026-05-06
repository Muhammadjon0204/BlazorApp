using Microsoft.AspNetCore.Http;

namespace Application.DTOs.LessonDTOs;

public class UpdateLessonDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public IFormFile? VideoUrl { get; set; }
    public IFormFile? MaterialUrl { get; set; }
    public int Order { get; set; }
}