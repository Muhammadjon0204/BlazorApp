using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Domain.Entities;
using MvcApp.Models;

namespace MvcApp.ViewComponents;

public class SidebarProfileViewComponent(UserManager<ApplicationUser> userManager) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (!HttpContext.User.Identity?.IsAuthenticated ?? true)
        {
            return View(new LayoutUserViewModel
            {
                FullName = "Гость",
                Email = "",
                Bio = "Войдите в аккаунт"
            });
        }

        var user = await userManager.GetUserAsync(HttpContext.User);

        if (user == null)
        {
            return View(new LayoutUserViewModel
            {
                FullName = "Гость",
                Bio = "Войдите в аккаунт"
            });
        }

        return View(new LayoutUserViewModel
        {
            FullName = $"{user.FirstName} {user.LastName}".Trim(),
            Email = user.Email ?? "",
            AvatarUrl = user.AvatarUrl,
            Bio = user.Bio
        });
    }
}