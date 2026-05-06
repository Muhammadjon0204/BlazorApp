using System.Net.Http.Json;
using BlazorApp.Models.Auth;
using BlazorApp.Models.Common;

namespace BlazorApp.ApiServices.Auth;

public class AuthApiService(HttpClient http)
{
    public async Task<ApiResponse<AuthResponseDto>?> LoginAsync(LoginDto dto)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
    }

    public async Task<ApiResponse<AuthResponseDto>?> RegisterAsync(RegisterDto dto)
    {
        var response = await http.PostAsJsonAsync("api/auth/register", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
    }

    public async Task<ApiResponse<MessageResponseDto>?> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var response = await http.PostAsJsonAsync("api/auth/forgot-password", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<MessageResponseDto>>();
    }

    public async Task<ApiResponse<MessageResponseDto>?> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var response = await http.PostAsJsonAsync("api/auth/reset-password", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<MessageResponseDto>>();
    }
    public async Task<ApiResponse<MessageResponseDto>?> ChangePasswordAsync(ChangePasswordDto dto)
    {
        var response = await http.PostAsJsonAsync("api/auth/change-password", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<MessageResponseDto>>();
    }
    
}