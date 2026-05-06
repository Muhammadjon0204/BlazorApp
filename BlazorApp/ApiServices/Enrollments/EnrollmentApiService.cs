using System.Net.Http.Headers;
using System.Net.Http.Json;
using BlazorApp.ApiServices.Auth;
using BlazorApp.Models.Common;
using BlazorApp.Models.Enrollments;

namespace BlazorApp.ApiServices.Enrollments;

public class EnrollmentApiService(HttpClient http, AuthStateService authState)
{
    public async Task<ApiResponse<GetEnrollmentDto>?> EnrollAsync(int courseId)
    {
        var token = await authState.GetTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Post, "api/enrollments");
        request.Content = JsonContent.Create(new AddEnrollmentDto { CourseId = courseId });

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<GetEnrollmentDto>>();
    }
    
    public async Task<ApiResponse<List<GetEnrollmentDto>>?> GetMyCoursesAsync()
    {
        var token = await authState.GetTokenAsync();

        using var request = new HttpRequestMessage(HttpMethod.Get, "api/enrollments/my");

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await http.SendAsync(request);
        return await response.Content.ReadFromJsonAsync<ApiResponse<List<GetEnrollmentDto>>>();
    }
}