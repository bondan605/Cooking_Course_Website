using MyApp.WebAPI.Models;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface ICourseService
    {
        Task<PagedResponse<IEnumerable<CourseDto>>> GetCoursesAsync(CourseQueryParameters parameters);

        Task<CourseDto?> GetCourseByIdAsync(int id);

        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto);
        Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto);

        Task<bool> DeleteCourseAsync(int id);

    }
}
