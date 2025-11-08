using System.Net.Http.Json;
using Frontend.Models;
using Frontend.Services.Interface;

namespace Frontend.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(HttpClient httpClient, ILogger<CategoryService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // ✅ Ambil semua kategori (paged response)
        public async Task<PagedResponse<IEnumerable<CategoryModel>>> GetAllCategoriesAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            string sortDirection = "asc",
            string? search = null)
        {
            try
            {
                var queryParams = new List<string>
                {
                    $"pageNumber={pageNumber}",
                    $"pageSize={pageSize}",
                    $"sortBy={sortBy}",
                    $"sortDirection={sortDirection}"
                };

                if (!string.IsNullOrEmpty(search))
                    queryParams.Add($"search={Uri.EscapeDataString(search)}");

                var queryString = string.Join("&", queryParams);
                var url = $"api/category?{queryString}";

                _logger.LogInformation("🔵 Fetching categories from: {Url}", url);

                var response = await _httpClient.GetFromJsonAsync<PagedResponse<IEnumerable<CategoryModel>>>(url);

                _logger.LogInformation("🟢 Received {Count} categories (Page {Page}/{TotalPages})",
                    response?.Data?.Count() ?? 0,
                    response?.PageNumber ?? 0,
                    response?.TotalPages ?? 0);

                return response ?? new PagedResponse<IEnumerable<CategoryModel>>
                {
                    Data = Enumerable.Empty<CategoryModel>(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching categories");
                return new PagedResponse<IEnumerable<CategoryModel>>
                {
                    Data = Enumerable.Empty<CategoryModel>(),
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        // ✅ Get Categories without pagination
        public async Task<List<CategoryModel>> GetCategoriesAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all categories without pagination...");
                var response = await _httpClient.GetFromJsonAsync<PagedResponse<List<CategoryModel>>>("api/category");

                if (response == null || response.Data == null)
                {
                    _logger.LogWarning("No categories found (empty response).");
                    return new List<CategoryModel>();
                }

                _logger.LogInformation("Retrieved {Count} categories.", response.Data.Count);
                return response.Data.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all categories (no pagination)");
                return new List<CategoryModel>();
            }
        }

        // ✅ Ambil kategori berdasarkan ID
        public async Task<CategoryModel?> GetCategoryByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching category with ID: {Id}", id);
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<CategoryModel>>($"api/category/{id}");

                if (response?.Data == null)
                    _logger.LogWarning("Category with ID {Id} not found.", id);
                else
                    _logger.LogInformation("Successfully retrieved category ID {Id}.", id);

                return response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching category ID {Id}", id);
                throw;
            }
        }

        // ✅ Tambah kategori baru
        public async Task<CategoryModel?> CreateCategoryAsync(CategoryCreateUpdateModel model)
        {
            try
            {
                _logger.LogInformation("Creating new category...");
                var response = await _httpClient.PostAsJsonAsync("api/category", model);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryModel>>();
                    _logger.LogInformation("Successfully created a new category.");
                    return result?.Data;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Failed to create category. API Response: {Response}", errorContent);

                    try
                    {
                        var error = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<string>>(errorContent);
                        throw new Exception(error?.Message ?? "Gagal menyimpan kategori.");
                    }
                    catch
                    {
                        throw new Exception($"Gagal menyimpan kategori: {errorContent}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                throw;
            }
        }

        // ✅ Update kategori
        public async Task<CategoryModel?> UpdateCategoryAsync(int id, CategoryCreateUpdateModel model)
        {
            try
            {
                _logger.LogInformation("Updating category ID {Id}", id);
                var response = await _httpClient.PutAsJsonAsync($"api/category/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<CategoryModel>>();
                    _logger.LogInformation("Successfully updated category ID {Id}.", id);
                    return result?.Data;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Failed to update category ID {Id}. API Response: {Response}", id, errorContent);

                    try
                    {
                        var error = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<string>>(errorContent);
                        throw new Exception(error?.Message ?? "Gagal memperbarui kategori.");
                    }
                    catch
                    {
                        throw new Exception($"Gagal memperbarui kategori: {errorContent}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category ID {Id}", id);
                throw;
            }
        }

        // ✅ Hapus kategori
        public async Task DeleteCategoryAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting category ID {Id}", id);
                var response = await _httpClient.DeleteAsync($"api/category/{id}");

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Category ID {Id} deleted successfully.", id);
                }
                else
                {
                    _logger.LogWarning("Failed to delete category ID {Id}. Status: {StatusCode}",
                        id, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category ID {Id}", id);
                throw;
            }
        }
    }
}
