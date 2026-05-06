using Infrastructure.Data;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MvcApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class InstructorsController(
    AppDbContext context,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var instructors = await userManager.GetUsersInRoleAsync("Instructor");

        var model = new List<InstructorListVm>();

        foreach (var instructor in instructors)
        {
            var courses = await context.Courses
                .Where(c => c.InstructorId == instructor.Id)
                .Include(c => c.Enrollments)
                .Include(c => c.Lessons)
                .ToListAsync();

            model.Add(new InstructorListVm
            {
                Id = instructor.Id,
                FullName = instructor.FullName ?? instructor.UserName ?? "Без имени",
                Email = instructor.Email ?? "",
                CoursesCount = courses.Count,
                StudentsCount = courses
                    .SelectMany(c => c.Enrollments)
                    .Where(e => e.Status == Domain.Constants.EnrollmentStatus.Active)
                    .Select(e => e.StudentId)
                    .Distinct()
                    .Count(),
                LessonsCount = courses.SelectMany(c => c.Lessons).Count()
            });
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var instructor = await userManager.FindByIdAsync(id.ToString());

        if (instructor == null)
        {
            return NotFound();
        }

        var courses = await context.Courses
            .Where(c => c.InstructorId == id)
            .Include(c => c.Category)
            .Include(c => c.Lessons)
            .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                    .ThenInclude(s => s.User)
            .ToListAsync();

        var model = new InstructorDetailsVm
        {
            Id = instructor.Id,
            FullName = instructor.FullName ?? instructor.UserName ?? "Без имени",
            Email = instructor.Email ?? "",
            AvatarUrl = instructor.AvatarUrl,
            Bio = instructor.Bio,

            Courses = courses.Select(c => new InstructorCourseVm
            {
                Id = c.Id,
                Title = c.Title,
                CategoryName = c.Category?.Name ?? "",
                LessonsCount = c.Lessons.Count,
                StudentsCount = c.Enrollments.Count,

                Lessons = c.Lessons
                    .OrderBy(l => l.Order)
                    .Select(l => new InstructorLessonVm
                    {
                        Id = l.Id,
                        Title = l.Title,
                        Order = l.Order
                    }).ToList(),

                Students = c.Enrollments
                    .Where(e => e.Status == Domain.Constants.EnrollmentStatus.Active)
                    .Select(e => new InstructorStudentVm
                    {
                        Id = e.Student.Id,
                        FullName = e.Student.User.FullName ?? "",
                        Email = e.Student.User.Email ?? "",
                        Progress = e.ProgressPercent
                    }).ToList()
            }).ToList()
        };

        return View(model);
    }
}

public class InstructorListVm
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int CoursesCount { get; set; }
    public int StudentsCount { get; set; }
    public int LessonsCount { get; set; }
}

public class InstructorDetailsVm
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }

    public List<InstructorCourseVm> Courses { get; set; } = new();
}

public class InstructorCourseVm
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string CategoryName { get; set; } = null!;
    public int LessonsCount { get; set; }
    public int StudentsCount { get; set; }

    public List<InstructorLessonVm> Lessons { get; set; } = new();
    public List<InstructorStudentVm> Students { get; set; } = new();
}

public class InstructorLessonVm
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int Order { get; set; }
}

public class InstructorStudentVm
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int Progress { get; set; }
}