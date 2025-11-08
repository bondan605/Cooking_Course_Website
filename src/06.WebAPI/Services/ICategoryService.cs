using MyApp.WebAPI.Models;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface ICategoryService
    {
        Task<PagedResponse<IEnumerable<CategoryDto>>> GetCategoriesAsync(CategoryQueryParameters parameters);
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto);
        Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto dto);
        Task<bool> DeleteCategoryAsync(int id);
    }
}

