using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorApp;
using BlazorApp.ApiServices.Auth;
using BlazorApp.ApiServices.Courses;
using BlazorApp.ApiServices.Enrollments;
using BlazorApp.ApiServices.Lessons;
using BlazorApp.ApiServices.Students;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5260/")
});

builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped<CourseApiService>();
builder.Services.AddScoped<EnrollmentApiService>();
builder.Services.AddScoped<LessonApiService>();
builder.Services.AddScoped<StudentProfileApiService>();
builder.Services.AddScoped<ProfileStateService>();

await builder.Build().RunAsync();