using System.Diagnostics;
using System.Security.Claims;
using Application.DTOs.CourseDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using MvcApp.Models;

namespace MvcApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ICourseService _courseService;
    private readonly IStudentRepository _studentRepository;

    public HomeController(
        ILogger<HomeController> logger,
        ICourseService courseService,
        IStudentRepository studentRepository)
    {
        _logger = logger;
        _courseService = courseService;
        _studentRepository = studentRepository;
    }

    public async Task<IActionResult> Index()
    {
        int? currentStudentId = null;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userIdText, out var userId))
            {
                var student = await _studentRepository.GetByUserIdAsync(userId);
                currentStudentId = student?.Id;
            }
        }

        var homeFilter = new CourseFilterDto
        {
            IsPublished = true,
            PageSize = 20
        };

        var result = await _courseService.GetAvailableCoursesForUserAsync(currentStudentId, homeFilter);

        if (result.IsSuccess && result.Data != null)
            return View(result.Data);

        return View(new List<UserCourseCardDto>());
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}