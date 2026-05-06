using System.Net.Http.Headers;
using System.Net.Http.Json;
using BlazorApp.ApiServices.Auth;
using BlazorApp.Models.Common;
using BlazorApp.Models.Courses;

namespace BlazorApp.ApiServices.Courses;

public class CourseApiService(HttpClient http, AuthStateService authState)
{
    public async Task<ApiResponse<List<UserCourseCardDto>>?> GetAvailableCoursesAsync(
        string? search = null,
        string? level = null)
    {
        var token = await authState.GetTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Get, BuildUrl(search, level));

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<List<UserCourseCardDto>>>();
    }

    private static string BuildUrl(string? search, string? level)
    {
        var query = new List<string>();

        if (!string.IsNullOrWhiteSpace(search))
            query.Add($"search={Uri.EscapeDataString(search)}");

        if (!string.IsNullOrWhiteSpace(level) && level != "all")
            query.Add($"level={Uri.EscapeDataString(level)}");

        var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";

        return $"api/courses/available{queryString}";
    }
}