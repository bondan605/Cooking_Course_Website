using System.Net.Http.Json;
using Frontend.Models;
using Frontend.Services.Interface;

namespace Frontend.Services
{
    public class CourseService : ICourseService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CourseService> _logger;

        public CourseService(HttpClient httpClient, ILogger<CourseService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // Get all courses

        public async Task<PagedResponse<IEnumerable<CourseModel>>> GetCoursesAsync(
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
                {
                    queryParams.Add($"search={Uri.EscapeDataString(search)}");
                }

                var queryString = string.Join("&", queryParams);
                var url = $"api/Courses?{queryString}";

                _logger.LogInformation("🔵 Fetching courses from: {Url}", url);

                var response = await _httpClient.GetFromJsonAsync<PagedResponse<IEnumerable<CourseModel>>>(url);

                _logger.LogInformation("🟢 Received {Count} courses (Page {Page}/{TotalPages})",
                    response?.Data?.Count() ?? 0,
                    response?.PageNumber ?? 0,
                    response?.TotalPages ?? 0);

                return response ?? new PagedResponse<IEnumerable<CourseModel>>
                {
                    Data = Enumerable.Empty<CourseModel>(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching courses");
                return new PagedResponse<IEnumerable<CourseModel>>
                {
                    Data = Enumerable.Empty<CourseModel>(),
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<CourseModel?> GetCourseByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<CourseModel>>($"api/Courses/{id}");
                return response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching course {Id}", id);
                return null;
            }
        }

        public async Task<List<CourseModel?>> GetCoursesByCategoryAsync(int categoryId)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<CourseModel>>>($"api/Courses?CategoryId={categoryId}");
                return response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching course category {CategoryId}", categoryId);
                return null;
            }
        }

        public async Task<CourseModel> CreateCourseAsync(CourseModel course)
        {
            try
            {
                var httpResponse = await _httpClient.PostAsJsonAsync("api/Courses", course);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    // 🚨 Baca konten error dari server (Biasanya JSON error validasi)
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();

                    // Catat errorContent ke konsol atau logger Anda
                    _logger.LogError($"API Error Details (Status {httpResponse.StatusCode}): {errorContent}");

                    // Lemparkan pengecualian agar kode Anda tetap berjalan seperti sebelumnya
                    httpResponse.EnsureSuccessStatusCode(); // Baris ini akan melempar 400
                }

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<CourseModel>>();
                return result?.Data ?? course;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                throw;
            }
        }

        // Edit Course
        public async Task<CourseModel?> UpdateCourseAsync(int id, CourseModel course)
        {
            try
            {
                var httpResponse = await _httpClient.PutAsJsonAsync($"api/Courses/{id}", course);
                //httpResponse.EnsureSuccessStatusCode();
                if (!httpResponse.IsSuccessStatusCode)
                {
                    // 🚨 Baca konten error dari server (Biasanya JSON error validasi)
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    // Catat errorContent ke konsol atau logger Anda
                    _logger.LogError($"API Error Details (Status {httpResponse.StatusCode}): {errorContent}");

                    //return null;
                    httpResponse.EnsureSuccessStatusCode();
                }
                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<CourseModel>>();
                return result?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course {Id}", id);
                return null;
            }
        }

        // Delete Course
        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var httpResponse = await _httpClient.DeleteAsync($"api/Courses/{id}");
                if (!httpResponse.IsSuccessStatusCode)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    _logger.LogError($"API Error Details (Status {httpResponse.StatusCode}): {errorContent}");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course {Id}", id);
                return false;
            }
        }

    }

}