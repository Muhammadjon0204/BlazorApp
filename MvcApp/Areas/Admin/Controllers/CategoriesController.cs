using Application.DTOs.CategoryDTOs;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MvcApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController(ICategoryService categoryService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await categoryService.GetAllAsync();

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Message ?? "Не удалось загрузить категории";
            return View(new List<GetCategoryDto>());
        }

        return View(result.Data ?? new List<GetCategoryDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new AddCategoryDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var result = await categoryService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError("", result.Message ?? "Не удалось создать категорию");
            return View(dto);
        }

        TempData["Success"] = "Категория успешно создана";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await categoryService.GetByIdAsync(id);

        if (!result.IsSuccess || result.Data == null)
            return RedirectToAction(nameof(Index));

        var dto = new UpdateCategoryDto
        {
            Name = result.Data.Name,
            Description = result.Data.Description
        };

        ViewBag.CategoryId = id;
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = id;
            return View(dto);
        }

        var result = await categoryService.UpdateAsync(id, dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError("", result.Message ?? "Не удалось обновить категорию");
            ViewBag.CategoryId = id;
            return View(dto);
        }

        TempData["Success"] = "Категория обновлена";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await categoryService.DeleteAsync(id);

        TempData[result.IsSuccess ? "Success" : "Error"] =
            result.IsSuccess ? "Категория удалена" : result.Message ?? "Не удалось удалить категорию";

        return RedirectToAction(nameof(Index));
    }
}