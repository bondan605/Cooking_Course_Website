using Frontend.Models;

namespace Frontend.Services.Interface
{
    public interface ICategoryService
    {
        Task<PagedResponse<IEnumerable<CategoryModel>>> GetAllCategoriesAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            string sortDirection = "asc",
            string? search = null);

        Task<List<CategoryModel>> GetCategoriesAsync();
        Task<CategoryModel?> GetCategoryByIdAsync(int id);
        Task<CategoryModel?> CreateCategoryAsync(CategoryCreateUpdateModel model);
        Task<CategoryModel?> UpdateCategoryAsync(int id, CategoryCreateUpdateModel model);
        Task DeleteCategoryAsync(int id);
    }
}
