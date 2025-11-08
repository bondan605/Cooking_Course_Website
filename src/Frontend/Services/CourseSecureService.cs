using Frontend.Helpers;
using Frontend.Models;
using MudBlazor;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Frontend.Services
{
    public class CourseSecureService
    {
        private readonly HttpHelper _httpHelper;
        private readonly ILogger<CourseSecureService> _logger;

        public CourseSecureService(HttpHelper httpHelper, ILogger<CourseSecureService> logger)
        {
            _httpHelper = httpHelper;
            _logger = logger;
        }

        public async Task<ApiResponse<object>> AddToCartAsync(object dto)
        {
            var response = await _httpHelper.PostAsync("api/Checkout/cart/add", dto);

            if (response == null)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "No response from server"
                };
            }

            try
            {
                var content = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
                return content ?? new ApiResponse<object>
                {
                    Success = false,
                    Message = "Failed to parse server response"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = $"Unexpected error: {ex.Message}"
                };
            }
        }


        public async Task<bool> CheckoutAsync(object dto)
        {
            var response = await _httpHelper.PostAsync("api/Checkout/checkout", dto);
            return response != null && response.IsSuccessStatusCode;
        }


        // 🔹 Get All Courses (pakai HttpHelper)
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
                    queryParams.Add($"search={Uri.EscapeDataString(search)}");

                var url = $"api/Courses?{string.Join("&", queryParams)}";

                var response = await _httpHelper.GetAsync<PagedResponse<IEnumerable<CourseModel>>>(url);
                return response ?? new PagedResponse<IEnumerable<CourseModel>>
                {
                    Data = Enumerable.Empty<CourseModel>(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching courses (secure)");
                return new PagedResponse<IEnumerable<CourseModel>>
                {
                    Data = Enumerable.Empty<CourseModel>(),
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        // 🔹 Get by ID
        public async Task<CourseModel?> GetCourseByIdAsync(int id)
        {
            try
            {
                var response = await _httpHelper.GetAsync<ApiResponse<CourseModel>>($"api/Courses/{id}");
                return response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching secure course {Id}", id);
                return null;
            }
        }

        // 🔹 Create
        public async Task<CourseModel?> CreateCourseAsync(CourseModel course)
        {
            try
            {
                var httpResponse = await _httpHelper.PostAsync("api/Courses", course);
                var responseContent = await httpResponse.Content.ReadAsStringAsync();

                ApiResponse<object>? apiError = null;
                if (!string.IsNullOrEmpty(responseContent))
                {
                    try
                    {
                        apiError = JsonSerializer.Deserialize<ApiResponse<object>>(responseContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch { /* ignore jika parsing gagal */ }
                }

                if (httpResponse.StatusCode == HttpStatusCode.Conflict)
                {
                    throw new ArgumentException(apiError?.Message ?? "Course name already exists.");
                }

                if (!httpResponse.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(apiError?.Message ?? $"API returned {httpResponse.StatusCode}");
                }


                //if (httpResponse == null || !httpResponse.IsSuccessStatusCode)
                //    return null;

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<CourseModel>>();
                return result?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating secure course");
                throw;
            }
        }

        // 🔹 Update
        public async Task<CourseModel?> UpdateCourseAsync(int id, CourseModel course)
        {
            try
            {
                var httpResponse = await _httpHelper.PutAsync($"api/Courses/{id}", course);

                var responseContent = await httpResponse.Content.ReadAsStringAsync();

                ApiResponse<object>? apiError = null;
                if (!string.IsNullOrEmpty(responseContent))
                {
                    try
                    {
                        apiError = JsonSerializer.Deserialize<ApiResponse<object>>(responseContent,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    }
                    catch { /* ignore jika parsing gagal */ }
                }

                if (httpResponse.StatusCode == HttpStatusCode.Conflict)
                {
                    throw new ArgumentException(apiError?.Message ?? "Course name already exists.");
                }

                if (!httpResponse.IsSuccessStatusCode)
                {
                    if (apiError != null && !string.IsNullOrEmpty(apiError.Message))
                        throw new InvalidOperationException(apiError.Message);

                    throw new InvalidOperationException(apiError?.Message ?? $"API returned {httpResponse.StatusCode}");
                }

                //if (httpResponse == null || !httpResponse.IsSuccessStatusCode)
                //    return null;

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<CourseModel>>();
                return result?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating secure course {Id}", id);
                throw;
            }
        }

        // 🔹 Delete
        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var httpResponse = await _httpHelper.DeleteAsync($"api/Courses/{id}");

                if (httpResponse == null)
                    return false;

                var json = await httpResponse.Content.ReadAsStringAsync();
                ApiResponse<object>? apiResponse = null;

                if (!string.IsNullOrEmpty(json))
                {
                    apiResponse = JsonSerializer.Deserialize<ApiResponse<object>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }

                if (!httpResponse.IsSuccessStatusCode)
                {
                    // Jika gagal, lempar error ke UI
                    if (apiResponse != null && !string.IsNullOrEmpty(apiResponse.Message))
                        throw new InvalidOperationException(apiResponse.Message);

                    throw new InvalidOperationException("Gagal menghapus course (unknown error).");
                }

                return apiResponse?.Success ?? true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting secure course {Id}", id);
                throw;
            }
        }

        public async Task<List<MyClassItem>> GetMyClassesAsync()
        {
            try
            {
                var response = await _httpHelper.GetAsync<ApiResponse<List<MyClassItem>>>("api/MyClass", requireAuth: true);

                if (response?.Data != null)
                    return response.Data;

                Console.WriteLine("⚠️ Tidak ada data yang dikembalikan dari API.");
                return new List<MyClassItem>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saat mengambil data MyClass: {ex.Message}");
                return new List<MyClassItem>();
            }
        }


    }
}
