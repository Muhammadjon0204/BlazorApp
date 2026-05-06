using Application.DTOs.UserDTOs;

namespace Application.Interfaces.Services;

public interface IUserService
{
    Task<List<GetUserDto>> GetAllAsync();
    Task<bool> ChangeRoleAsync(int userId, string role);
}