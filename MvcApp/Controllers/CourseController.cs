using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Application.Interfaces.Services;
using Application.DTOs.CourseDTOs; // Не забудь добавить этот namespace
using Microsoft.AspNetCore.Authorization;

namespace MvcApp.Controllers
{
    [Authorize]
    public class CourseController(ICourseService courseService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(CourseFilterDto filter)
        {
            int? studentId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

            var result = await courseService.GetAvailableCoursesForUserAsync(studentId, filter);

            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            return View();
        }
    }
}