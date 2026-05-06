using System.Net.Http.Headers;
using System.Net.Http.Json;
using BlazorApp.ApiServices.Auth;
using BlazorApp.Models.Common;
using BlazorApp.Models.Lessons;

namespace BlazorApp.ApiServices.Lessons;

public class LessonApiService(HttpClient http, AuthStateService authState)
{
    public async Task<ApiResponse<List<GetLessonDto>>?> GetByCourseIdAsync(int courseId)
    {
        var token = await authState.GetTokenAsync();

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/courses/{courseId}/lessons"
        );

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<List<GetLessonDto>>>();
    }
}