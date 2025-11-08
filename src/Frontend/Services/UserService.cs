using Frontend.Helpers;
using Frontend.Models;
using Frontend.Services.Interface;
using MudBlazor;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Frontend.Services
{
    public class UserService : IUserService
    {
        private readonly HttpHelper _httpClient;
        private readonly ILogger<UserService> _logger;

        public UserService(HttpHelper httpClient, ILogger<UserService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // 🔹 Ambil semua user (dengan pagination)
        public async Task<PagedResponse<IEnumerable<UserModel>>> GetAllUsersAsync(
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
                var url = $"api/user?{queryString}";
                Console.WriteLine($"🔍 SortBy: {sortBy}, SortDirection: {sortDirection}");

                _logger.LogInformation("🔵 Fetching users from: {Url}", url);

                var response = await _httpClient.GetAsync<PagedResponse<IEnumerable<UserModel>>>(url);

                _logger.LogInformation("🟢 Received {Count} users (Page {Page}/{TotalPages})",
                    response?.Data?.Count() ?? 0,
                    response?.PageNumber ?? 0,
                    response?.TotalPages ?? 0);

                return response ?? new PagedResponse<IEnumerable<UserModel>>
                {
                    Data = Enumerable.Empty<UserModel>(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error fetching users");
                return new PagedResponse<IEnumerable<UserModel>>
                {
                    Data = Enumerable.Empty<UserModel>(),
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        // 🔹 Ambil user berdasarkan ID
        public async Task<ApiResponse<UserModel>> GetUserByIdAsync(int id)
        {
    _logger.LogInformation("Fetching user with ID: {Id}", id);
        try
        {
            var response = await _httpClient.GetAsync<ApiResponse<UserModel>>($"api/user/{id}");
            if (response == null || response.Data == null)
            {
                _logger.LogWarning("User with ID {Id} not found", id);
                return new ApiResponse<UserModel> { Success = false, Message = "User not found" };
            }

            _logger.LogInformation("Successfully fetched user {Id}", id);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching user with ID {Id}", id);
            return new ApiResponse<UserModel> { Success = false, Message = ex.Message };
        }
    }

        // 🔹 Tambah user baru
        public async Task<ApiResponse<UserModel>> CreateUserAsync(UserCreateModel model)
        {
            _logger.LogInformation("Creating user: {@Model}", model);
            try
            {
                var response = await _httpClient.PostAsync("api/user", model);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserModel>>();
                    _logger.LogInformation("✅ User created successfully: {Email}", model.Email);
                    return result ?? new ApiResponse<UserModel> { Success = false, Message = "Empty response from server." };
                }

                var error = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
                _logger.LogWarning("⚠️ Failed to create user: {Message}", error?.Message ?? response.ReasonPhrase);
                return new ApiResponse<UserModel>
                {
                    Success = false,
                    Message = error?.Message ?? $"Request failed: {response.StatusCode}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception occurred while creating user: {@Model}", model);
                return new ApiResponse<UserModel> { Success = false, Message = ex.Message };
            }
        }

        // 🔹 Update user
        public async Task<ApiResponse<UserModel>> UpdateUserAsync(int id, UserUpdateModel model)
        {
            _logger.LogInformation("Updating user with ID: {Id}", id);
            try
            {
                var response = await _httpClient.PutAsync($"api/user/{id}", model);
                _logger.LogInformation("📥 Response Status: {StatusCode}", response.StatusCode);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserModel>>();
                    _logger.LogInformation("✅ User {Id} updated successfully", id);
                    return result ?? new ApiResponse<UserModel> { Success = false, Message = "Empty response from server." };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("⚠️ Raw error response: {Raw}", errorContent);

                    // 🔍 Coba deserialisasi ke objek supaya bisa ambil pesan error-nya
                    var errorResponse = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<object>>(
                        errorContent,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    var userMessage = errorResponse?.Message ?? "Failed to update user due to unknown error.";

                    _logger.LogWarning("⚠️ Failed to update user {Id}. API message: {Message}", id, userMessage);
                    _logger.LogDebug("Full API response for user {Id}: {Raw}", id, errorContent);

                    return new ApiResponse<UserModel>
                    {
                        Success = false,
                        Message = userMessage // 👈 hanya tampilkan pesan singkat ke UI
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception occurred while updating user {Id}", id);
                return new ApiResponse<UserModel> { Success = false, Message = ex.Message };
            }
        }

        // 🔹 Hapus user
        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            _logger.LogInformation("Attempting to delete user with ID: {Id}", id);
            try
            {
                var response = await _httpClient.DeleteAsync($"api/user/{id}");

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("✅ Successfully deleted user with ID: {Id}", id);

                    var content = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrWhiteSpace(content))
                    {
                        return new ApiResponse<bool>
                        {
                            Success = true,
                            Data = true,
                            Message = "User deleted successfully."
                        };
                    }

                    var result = System.Text.Json.JsonSerializer.Deserialize<ApiResponse<bool>>(content, new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    return result ?? new ApiResponse<bool>
                    {
                        Success = true,
                        Data = true,
                        Message = "User deleted successfully."
                    };
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("⚠️ Failed to delete user {Id}. Response: {Error}", id, errorContent);
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = $"Failed to delete user: {errorContent}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Exception occurred while deleting user {Id}", id);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = $"Error deleting user: {ex.Message}"
                };
            }
        }
    }
}
