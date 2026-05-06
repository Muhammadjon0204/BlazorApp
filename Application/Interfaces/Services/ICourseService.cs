using Application.Common;
using Application.DTOs.CourseDTOs;
using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services;

public interface ICourseService
{
    Task<Result<PagedResult<GetCourseDto>>> GetAllAsync(CourseFilterDto filter);
    Task<Result<GetCourseDto>> GetByIdAsync(int id);
    Task<Result<GetCourseDto>> AddAsync(AddCourseDto dto);
    Task<Result<GetCourseDto>> UpdateAsync(int id, UpdateCourseDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<bool>> PublishAsync(int id);
    Task<Result<string>> UpdateThumbnailAsync(int id, IFormFile file);
    Task<Result<List<UserCourseCardDto>>> GetAvailableCoursesForUserAsync(int? studentId , CourseFilterDto filter);
}