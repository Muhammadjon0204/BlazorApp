using System.Net.Http.Headers;
using System.Net.Http.Json;
using BlazorApp.ApiServices.Auth;
using BlazorApp.Models.Common;
using BlazorApp.Models.Students;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorApp.ApiServices.Students;

public class StudentProfileApiService(HttpClient http, AuthStateService authState)
{
    public async Task<ApiResponse<GetStudentDto>?> GetMeAsync()
    {
        var token = await authState.GetTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/students/me");

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<GetStudentDto>>();
    }

    public async Task<ApiResponse<GetStudentDto>?> UpdateMeAsync(UpdateStudentDto dto, IBrowserFile? avatar)
    {
        var token = await authState.GetTokenAsync();

        using var content = new MultipartFormDataContent
        {
            { new StringContent(dto.Address ?? string.Empty), "Address" },
            { new StringContent(dto.Bio ?? string.Empty), "Bio" }
        };

        if (avatar != null)
        {
            var fileContent = new StreamContent(avatar.OpenReadStream(maxAllowedSize: 5 * 1024 * 1024));
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(avatar.ContentType);
            content.Add(fileContent, "AvatarUrl", avatar.Name);
        }

        using var request = new HttpRequestMessage(HttpMethod.Put, "api/students/me");
        request.Content = content;

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<GetStudentDto>>();
    }

    public static string BuildFileUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return "";

        if (url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return url;

        return $"http://localhost:5260/{url.TrimStart('/')}";
    }
}