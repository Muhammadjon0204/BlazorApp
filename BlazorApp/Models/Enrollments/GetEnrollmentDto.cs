using BlazorApp.Models.Common;

namespace BlazorApp.Models.Enrollments;

public class GetEnrollmentDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }

    public string CourseTitle { get; set; } = "";
    public string StudentFullName { get; set; } = "";

    public string? CourseImageUrl { get; set; }
    public string? InstructorName { get; set; }
    public string? CategoryName { get; set; }

    public int LessonsCount { get; set; }

    public EnrollmentStatus Status { get; set; }
    public int ProgressPercent { get; set; }

    public DateTime EnrolledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}