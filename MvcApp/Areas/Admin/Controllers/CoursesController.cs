using Application.DTOs.CourseDTOs;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MvcApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CoursesController(
    ICourseService courseService,
    ICategoryService categoryService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CourseFilterDto filter)
    {
        filter.PageSize = 100;

        var coursesResult = await courseService.GetAllAsync(filter);
        var categoriesResult = await categoryService.GetAllAsync();

        ViewBag.Categories = categoriesResult.Data ?? [];
        ViewBag.Filter = filter;

        if (!coursesResult.IsSuccess || coursesResult.Data == null)
        {
            TempData["Error"] = coursesResult.Message ?? "Не удалось загрузить курсы";
            return View(new List<GetCourseDto>());
        }

        var instructors = await userManager.GetUsersInRoleAsync("Instructor");

        ViewBag.Instructors = instructors.Select(i => new SelectListItem
        {
            Value = i.Id.ToString(),
            Text = i.FullName ?? i.Email ?? i.UserName ?? $"Instructor #{i.Id}"
        }).ToList();
        
        return View(coursesResult.Data.Items.ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCreateDataAsync();
        return View(new AddCourseDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddCourseDto dto)
    {
        if (!ModelState.IsValid)
        {
            await LoadCreateDataAsync();
            return View(dto);
        }

        var instructor = await userManager.FindByIdAsync(dto.InstructorId.ToString());

        if (instructor == null || !await userManager.IsInRoleAsync(instructor, "Instructor"))
        {
            ModelState.AddModelError(nameof(dto.InstructorId), "Выберите корректного инструктора");
            await LoadCreateDataAsync();
            return View(dto);
        }

        var result = await courseService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError("", result.Message ?? "Не удалось создать курс");
            await LoadCreateDataAsync();
            return View(dto);
        }

        TempData["Success"] = "Курс успешно создан";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateCourseDto dto)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Проверьте данные курса";
            return RedirectToAction(nameof(Index));
        }

        var result = await courseService.UpdateAsync(id, dto);

        TempData[result.IsSuccess ? "Success" : "Error"] =
            result.IsSuccess ? "Курс обновлён" : result.Message ?? "Не удалось обновить курс";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Publish(int id)
    {
        
        var result = await courseService.PublishAsync(id);
        
        
        TempData[result.IsSuccess ? "Success" : "Error"] =
            result.IsSuccess ? "Статус публикации изменён" : result.Message ?? "Не удалось изменить статус";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await courseService.DeleteAsync(id);

        TempData[result.IsSuccess ? "Success" : "Error"] =
            result.IsSuccess ? "Курс удалён" : result.Message ?? "Не удалось удалить курс";

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCreateDataAsync()
    {
        var categoriesResult = await categoryService.GetAllAsync();

        ViewBag.Categories = categoriesResult.Data?
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToList() ?? new List<SelectListItem>();

        var instructors = await userManager.GetUsersInRoleAsync("Instructor");

        ViewBag.Instructors = instructors
            .Select(i => new SelectListItem
            {
                Value = i.Id.ToString(),
                Text = i.FullName ?? i.Email ?? i.UserName ?? $"Instructor #{i.Id}"
            })
            .ToList();
    }
}