using Frontend.Models;

namespace Frontend.Services.Interface
{
    public interface ICourseService
    {
        Task<PagedResponse<IEnumerable<CourseModel>>> GetCoursesAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            string sortDirection = "asc",
            string? search = null);
        Task<CourseModel?> GetCourseByIdAsync(int id);

        Task<List<CourseModel?>> GetCoursesByCategoryAsync(int categoryId);
        Task<CourseModel> CreateCourseAsync(CourseModel course);
        Task<CourseModel?> UpdateCourseAsync(int id, CourseModel course);
        Task<bool> DeleteCourseAsync(int id);

    }
}
