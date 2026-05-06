using Application.DTOs.UserDTOs;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class UserService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole<int>> roleManager
) : IUserService
{
    public async Task<List<GetUserDto>> GetAllAsync()
    {
        var users = userManager.Users.ToList();
        var result = new List<GetUserDto>();

        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);

            result.Add(new GetUserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "Student"
            });
        }

        return result;
    }

    public async Task<bool> ChangeRoleAsync(int userId, string role)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        var currentRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, currentRoles);

        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole<int>(role));

        var result = await userManager.AddToRoleAsync(user, role);

        return result.Succeeded;
    }
}