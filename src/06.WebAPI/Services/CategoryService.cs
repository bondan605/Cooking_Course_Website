using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ApplicationDbContext context, IMapper mapper, ILogger<CategoryService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        // ================= GET ALL CATEGORIES ===================
        public async Task<PagedResponse<IEnumerable<CategoryDto>>> GetCategoriesAsync(CategoryQueryParameters parameters)
        {
            try
            {
                var query = _context.Categories.AsQueryable();

                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(c =>
                        c.CategoryName.Contains(parameters.Search) ||
                        c.Description.Contains(parameters.Search));
                }

                query = parameters.SortBy?.ToLower() switch
                {
                    "createdat" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(c => c.CreatedAt)
                        : query.OrderBy(c => c.CreatedAt),
                    _ => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(c => c.CategoryName)
                        : query.OrderBy(c => c.CategoryName)
                };

                var totalRecords = await query.CountAsync();
                var categories = await query
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync();

                var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

                return PagedResponse<IEnumerable<CategoryDto>>.Create(
                    categoryDtos,
                    parameters.PageNumber,
                    parameters.PageSize,
                    totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching categories");
                throw; // middleware global akan tangani
            }
        }

        // ================= GET BY ID ===================
        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            return _mapper.Map<CategoryDto>(category);
        }

        // ================= CREATE ===================
        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            if (string.IsNullOrWhiteSpace(createCategoryDto.CategoryName))
                throw new ArgumentException("Category name is required");

            bool exists = await _context.Categories
                .AnyAsync(c => c.CategoryName.ToLower() == createCategoryDto.CategoryName.ToLower());

            if (exists)
                throw new InvalidOperationException("Category name already exists");

            var category = _mapper.Map<Category>(createCategoryDto);
            category.CreatedAt = DateTime.UtcNow;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created new category: {CategoryName} (ID: {Id})",
                category.CategoryName, category.CategoryId);

            return _mapper.Map<CategoryDto>(category);
        }

        // ================= UPDATE ===================
        public async Task<CategoryDto?> UpdateCategoryAsync(int id, UpdateCategoryDto updateDto)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            if (string.IsNullOrWhiteSpace(updateDto.CategoryName))
                throw new ArgumentException("Category name cannot be empty");

            bool duplicate = await _context.Categories
                .AnyAsync(c => c.CategoryName.ToLower() == updateDto.CategoryName.ToLower() && c.CategoryId != id);

            if (duplicate)
                throw new InvalidOperationException("Another category with the same name already exists");

            _mapper.Map(updateDto, category);
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated category: {CategoryName} (ID: {Id})",
                category.CategoryName, category.CategoryId);

            return _mapper.Map<CategoryDto>(category);
        }

        // ================= DELETE ===================
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found");

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted category ID: {Id}", id);
            return true;
        }
    }
}
