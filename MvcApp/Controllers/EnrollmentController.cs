using System.Security.Claims;
using Application.DTOs.EnrollmentDTOs;
using Application.Interfaces.Services;
using Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MvcApp.Controllers;

public class EnrollmentController(
    IEnrollmentService enrollmentService,
    IStudentRepository studentRepository) : Controller
{
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Enroll(int courseId)
    {
        var userIdText = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdText, out var userId))
        {
            TempData["Error"] = "Ошибка авторизации";
            return RedirectToAction("Index", "Course");
        }

        var student = await studentRepository.GetByUserIdAsync(userId);

        if (student == null)
        {
            TempData["Error"] = "Студент не найден";
            return RedirectToAction("Index", "Course");
        }

        var result = await enrollmentService.EnrollAsync(new AddEnrollmentDto
        {
            CourseId = courseId,
            StudentId = student.Id
        });

        TempData[result.IsSuccess ? "Success" : "Error"] =
            result.IsSuccess
                ? "Вы успешно записались на курс"
                : result.Message;

        return RedirectToAction("Index", "Home");
    }
}