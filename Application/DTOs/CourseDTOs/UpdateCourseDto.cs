    using Domain.Constants;
    using Microsoft.AspNetCore.Http;

    namespace Application.DTOs.CourseDTOs;

    public class UpdateCourseDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public CourseLevel Level { get; set; }
        public IFormFile? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public int InstructorId { get; set; }
    }