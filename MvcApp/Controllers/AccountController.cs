using Application.DTOs.AuthDTOs;
using Application.Interfaces.Services.AuthService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Domain.Entities;
using MvcApp.Models; // Убедись, что UserSettingViewModel здесь

namespace MvcApp.Controllers;

public class AccountController(
    IAuthService authService,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager) : Controller
{
    #region Auth Methods (Login, Register, Logout)

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await authService.LoginAsync(dto);

        if (result.IsSuccess)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user != null)
            {
                await signInManager.SignInAsync(user, isPersistent: true);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);

                if (await userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }

                return RedirectToAction("Index", "Home");
                
            }
        }

        ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
        ViewBag.ReturnUrl = returnUrl;
        return View(dto);
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await authService.RegisterAsync(dto);

        if (result.IsSuccess)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user != null)
            {
                await signInManager.SignInAsync(user, isPersistent: false);
            }
            

            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, result.Message ?? "Ошибка при регистрации");
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }

    #endregion

    #region Password Recovery

    [HttpGet]
    public IActionResult ForgotPassword() => View();

    [HttpPost]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var result = await authService.ForgotPasswordAsync(dto);
        if (result.IsSuccess)
        {
            return RedirectToAction("ResetPassword", new { email = dto.Email });
        }

        ModelState.AddModelError("", "Пользователь не найден");
        return View();
    }

    [HttpGet]
    public IActionResult ResetPassword(string email)
    {
        return View(new ResetPasswordDto { Email = email });
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var result = await authService.ResetPasswordAsync(dto);
        if (result.IsSuccess)
        {
            return RedirectToAction("Login");
        }

        ModelState.AddModelError("", result.Message ?? "Неверный код");
        return View(dto);
    }

    #endregion

    #region User Settings & Profile

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        var model = new UserSettingViewModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Bio = user.Bio,
            AvatarUrl = user.AvatarUrl,
            Email = user.Email!
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSettings(UserSettingViewModel model, IFormFile? avatarFile)
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null) return RedirectToAction("Login");

        // 1. Обновляем профиль
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Bio = model.Bio;
        
        // Синхронизируем FullName (так как оно обязательное в твоей модели)
        user.FullName = $"{model.FirstName} {model.LastName}".Trim();

        // 2. Загрузка аватара
        if (avatarFile != null && avatarFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(avatarFile.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/avatars", fileName);

            // Создаем папку если нет
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await avatarFile.CopyToAsync(stream);
            }
            user.AvatarUrl = "/uploads/avatars/" + fileName;
        }

        // 3. Смена пароля
        if (!string.IsNullOrEmpty(model.OldPassword) && !string.IsNullOrEmpty(model.NewPassword))
        {
            var passResult = await userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!passResult.Succeeded)
            {
                foreach (var error in passResult.Errors)
                    ModelState.AddModelError("", error.Description);
                return View("Settings", model);
            }
        }

        var result = await userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            await signInManager.RefreshSignInAsync(user);
            TempData["SuccessMessage"] = "Настройки успешно сохранены";
            return RedirectToAction(nameof(Settings));
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View("Settings", model);
    }

    #endregion
}