using BlazorApp.Models.Auth;
using Microsoft.JSInterop;

namespace BlazorApp.ApiServices.Auth;

public class AuthStateService(IJSRuntime js)
{
    public async Task SaveAuthAsync(AuthResponseDto user)
    {
        await js.InvokeVoidAsync("localStorage.setItem", "token", user.Token);
        await js.InvokeVoidAsync("localStorage.setItem", "fullName", user.FullName);
        await js.InvokeVoidAsync("localStorage.setItem", "email", user.Email);
        await js.InvokeVoidAsync("localStorage.setItem", "role", user.Role);
    }

    public async Task<string?> GetTokenAsync()
    {
        return await js.InvokeAsync<string?>("localStorage.getItem", "token");
    }

    public async Task<string?> GetRoleAsync()
    {
        return await js.InvokeAsync<string?>("localStorage.getItem", "role");
    }

    public async Task<string?> GetFullNameAsync()
    {
        return await js.InvokeAsync<string?>("localStorage.getItem", "fullName");
    }

    public async Task<string?> GetEmailAsync()
    {
        return await js.InvokeAsync<string?>("localStorage.getItem", "email");
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }

    public async Task LogoutAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", "token");
        await js.InvokeVoidAsync("localStorage.removeItem", "fullName");
        await js.InvokeVoidAsync("localStorage.removeItem", "email");
        await js.InvokeVoidAsync("localStorage.removeItem", "role");
    }
}