using BlazorApp.Models.Common;

namespace BlazorApp.Models.Courses;

public class UserCourseCardDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public CourseLevel Level { get; set; }
    public string CategoryName { get; set; } = "";
    public string InstructorName { get; set; } = "";
    public string? Description { get; set; }
    public int LessonsCount { get; set; }
    public bool IsEnrolled { get; set; }
    public int ProgressPercent { get; set; }
    public EnrollmentStatus? Status { get; set; }
}