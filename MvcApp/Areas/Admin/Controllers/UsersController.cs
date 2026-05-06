using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MvcApp.Areas.Admin.Controllers;
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<int>> _roleManager;
    private readonly AppDbContext _context;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        AppDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = _userManager.Users.ToList();
        var model = new List<UserRowViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            model.Add(new UserRowViewModel
            {
                Id = user.Id,
                FullName = user.FullName ?? user.UserName ?? "Без имени",
                Email = user.Email ?? "Email не указан",
                Role = roles.FirstOrDefault() ?? "Student"
            });
        }

        return View(model);
    }

    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ChangeRole(int userId, string role)
{
    var user = await _userManager.FindByIdAsync(userId.ToString());

    if (user == null)
    {
        TempData["Error"] = "Пользователь не найден";
        return RedirectToAction(nameof(Index));
    }

    if (userId == 1)
    {
        TempData["Error"] = "Роль главного администратора нельзя изменить";
        return RedirectToAction(nameof(Index));
    }

    if (!await _roleManager.RoleExistsAsync(role))
        await _roleManager.CreateAsync(new IdentityRole<int>(role));

    var currentRoles = await _userManager.GetRolesAsync(user);

    var wasInstructor = currentRoles.Contains("Instructor");
    var changingFromInstructor = wasInstructor && role != "Instructor";

    if (changingFromInstructor)
    {
        var instructorCourses = await _context.Courses
            .Where(c => c.InstructorId == userId)
            .ToListAsync();

        if (instructorCourses.Any())
        {
            var admin = await _userManager.FindByIdAsync("1");

            if (admin == null)
            {
                TempData["Error"] = "Главный администратор не найден";
                return RedirectToAction(nameof(Index));
            }

            foreach (var course in instructorCourses)
            {
                course.InstructorId = admin.Id;
                course.IsPublished = false;
            }

            await _context.SaveChangesAsync();
        }
    }

    if (currentRoles.Any())
        await _userManager.RemoveFromRolesAsync(user, currentRoles);

    var result = await _userManager.AddToRoleAsync(user, role);

    if (!result.Succeeded)
    {
        TempData["Error"] = "Не удалось изменить роль";
        return RedirectToAction(nameof(Index));
    }

    TempData["Success"] = changingFromInstructor
        ? "Роль изменена. Курсы переданы главному администратору и сняты с публикации."
        : "Роль успешно изменена";

    return RedirectToAction(nameof(Index));
}
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (id == 1)
        {
            TempData["Error"] = "Главного администратора удалить нельзя";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id.ToString());

        if (user == null)
        {
            TempData["Error"] = "Пользователь не найден";
            return RedirectToAction(nameof(Index));
        }

        var hasCourses = await _context.Courses.AnyAsync(c => c.InstructorId == id);

        if (hasCourses)
        {
            TempData["Error"] = "Нельзя удалить инструктора, у которого есть курсы";
            return RedirectToAction(nameof(Index));
        }

        var student = await _context.Students
            .Include(s => s.Enrollments)
            .FirstOrDefaultAsync(s => s.UserId == id);

        if (student != null && student.Enrollments.Any())
        {
            TempData["Error"] = "Нельзя удалить студента, у которого есть записи на курсы";
            return RedirectToAction(nameof(Index));
        }

        if (student != null)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        var result = await _userManager.DeleteAsync(user);

        TempData[result.Succeeded ? "Success" : "Error"] =
            result.Succeeded ? "Пользователь удалён" : "Не удалось удалить пользователя";

        return RedirectToAction(nameof(Index));
    }
    
    
}

public class UserRowViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
}