// Application/Services/CourseService.cs

using Application.Common;
using Application.DTOs.CourseDTOs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CourseService(
    ICourseRepository repository,
    ILogger<CourseService> logger,
    IFileService fileService) : ICourseService
{
    public async Task<Result<PagedResult<GetCourseDto>>> GetAllAsync(CourseFilterDto filter)
    {
        try
        {
            var paged = await repository.GetFilteredAsync(filter);
            var dtos = paged.Items.Select(c => new GetCourseDto
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                Price = c.Price,
                Level = c.Level,
                IsPublished = c.IsPublished,
                CreatedAt = c.CreatedAt,
                CategoryId = c.CategoryId,
                CategoryName = c.Category?.Name ?? "",
                InstructorId = c.InstructorId,
                InstructorName = c.Instructor.FullName
            }).ToList();

            var result = PagedResult<GetCourseDto>.Create(dtos, paged.TotalCount, paged.Page, paged.PageSize);
            return Result<PagedResult<GetCourseDto>>.Success(result);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при получении списка курсов");
            return Result<PagedResult<GetCourseDto>>.Failure("Произошла ошибка при получении курсов");
        }
    }

    public async Task<Result<GetCourseDto>> GetByIdAsync(int id)
    {
        try
        {
            var course = await repository.GetWithDetailsAsync(id);
            if (course == null)
                return Result<GetCourseDto>.NotFound($"Курс с Id {id} не найден");

            return Result<GetCourseDto>.Success(new GetCourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                ImageUrl = course.ImageUrl,
                Price = course.Price,
                Level = course.Level,
                IsPublished = course.IsPublished,
                CreatedAt = course.CreatedAt,
                CategoryId = course.CategoryId,
                CategoryName = course.Category?.Name ?? "",
                InstructorId = course.InstructorId,
                InstructorName = course.Instructor.FullName
            });
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при получении курса по Id: {Id}", id);
            return Result<GetCourseDto>.Failure("Произошла ошибка при получении курса");
        }
    }

    public async Task<Result<GetCourseDto>> AddAsync(AddCourseDto dto)
    {
        try
        {
            string? imagePath = null;
            if (dto.ImageUrl != null)
            {
                imagePath = await fileService.SaveFileAsync(dto.ImageUrl, "courses");
            }

            var entity = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Level = dto.Level,
                CategoryId = dto.CategoryId,
                IsPublished = false,
                InstructorId = dto.InstructorId,
                CreatedAt = DateTime.UtcNow,
                ImageUrl = imagePath
            };

            var created = await repository.AddAsync(entity);
            logger.LogInformation("Курс успешно добавлен: {Title}", created.Title);

            return Result<GetCourseDto>.Success(new GetCourseDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Price = created.Price,
                Level = created.Level,
                IsPublished = created.IsPublished,
                CreatedAt = created.CreatedAt
            });
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при добавлении курса");
            return Result<GetCourseDto>.Failure("Не удалось добавить курс");
        }
    }

    public async Task<Result<GetCourseDto>> UpdateAsync(int id, UpdateCourseDto dto)
    {
        try
        {
            var exist = await repository.GetByIdAsync(id);
            if (exist == null)
                return Result<GetCourseDto>.NotFound($"Курс с Id {id} не найден");

            if (dto.ImageUrl != null)
            {
                if (!string.IsNullOrEmpty(exist.ImageUrl))
                {
                    fileService.DeleteFile(exist.ImageUrl);
                }

                exist.ImageUrl = await fileService.SaveFileAsync(dto.ImageUrl, "courses");
            }

            exist.Title = dto.Title;
            exist.Description = dto.Description;
            exist.Price = dto.Price;
            exist.Level = dto.Level;
            exist.CategoryId = dto.CategoryId;
            exist.InstructorId = dto.InstructorId;

            var updated = await repository.UpdateAsync(exist);
            return Result<GetCourseDto>.Success(new GetCourseDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                Price = updated.Price,
                Level = updated.Level,
                IsPublished = updated.IsPublished,
                CreatedAt = updated.CreatedAt,
                InstructorId = updated.InstructorId
            });
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при обновлении курса Id: {Id}", id);
            return Result<GetCourseDto>.Failure("Не удалось обновить курс");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var exist = await repository.GetByIdAsync(id);
            if (exist == null)
                return Result<bool>.NotFound($"Курс с Id {id} не найден");

            fileService.DeleteFile(exist.ImageUrl);

            await repository.DeleteAsync(exist);
            return Result<bool>.Success(true);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при удалении курса Id: {Id}", id);
            return Result<bool>.Failure("Не удалось удалить курс");
        }
    }

    public async Task<Result<bool>> PublishAsync(int id)
    {
        try
        {
            var exist = await repository.GetByIdAsync(id);
            if (exist == null)
                return Result<bool>.NotFound($"Курс с Id {id} не найден");

            if (exist.InstructorId == 1)
            {
                exist.IsPublished = false;
                await repository.UpdateAsync(exist);

                return Result<bool>.Failure("Нельзя опубликовать курс без назначенного инструктора");
            }

            exist.IsPublished = !exist.IsPublished;
            await repository.UpdateAsync(exist);

            logger.LogInformation("Курс Id {Id} — IsPublished = {Status}", id, exist.IsPublished);
            return Result<bool>.Success(exist.IsPublished);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при публикации курса Id: {Id}", id);
            return Result<bool>.Failure("Не удалось изменить статус публикации");
        }
    }

    public async Task<Result<string>> UpdateThumbnailAsync(int id, IFormFile file)
    {
        try
        {
            var course = await repository.GetByIdAsync(id);
            if (course == null) return Result<string>.NotFound("Курс не найден");

            if (!string.IsNullOrEmpty(course.ImageUrl))
            {
                fileService.DeleteFile(course.ImageUrl);
            }

            var newPath = await fileService.SaveFileAsync(file, "thumbnails");

            course.ImageUrl = newPath;
            await repository.UpdateAsync(course);

            return Result<string>.Success(newPath);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка при обновлении миниатюры курса {Id}", id);
            return Result<string>.Failure("Не удалось сохранить изображение");
        }
    }

    // Теперь принимаем и ID студента, и объект фильтра
    public async Task<Result<List<UserCourseCardDto>>> GetAvailableCoursesForUserAsync(int? studentId,
        CourseFilterDto uiFilter)
    {
        try
        {
            // Используем фильтр с фронтенда, но форсируем IsPublished = true для безопасности
            uiFilter.IsPublished = true;

            var paged = await repository.GetFilteredAsync(uiFilter);
            var courses = paged.Items;

            var dtos = courses.Select(c =>
            {
                var userEnrollment = studentId.HasValue
                    ? c.Enrollments.FirstOrDefault(e => e.StudentId == studentId.Value)
                    : null;

                return new UserCourseCardDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ImageUrl = c.ImageUrl,
                    Price = c.Price,
                    Level = c.Level,
                    CategoryName = c.Category?.Name ?? "Общее",
                    InstructorName = c.Instructor.FullName,
                    LessonsCount = c.Lessons?.Count ?? 0,
                    IsEnrolled = userEnrollment != null,
                    ProgressPercent = userEnrollment?.ProgressPercent ?? 0,
                    Status = userEnrollment?.Status
                };
            }).ToList();

            return Result<List<UserCourseCardDto>>.Success(dtos);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Ошибка в GetAvailableCoursesForUserAsync");
            return Result<List<UserCourseCardDto>>.Failure("Не удалось загрузить курсы");
        }
    }
}