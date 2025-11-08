using Frontend.Helpers;
using Frontend.Models;
using Frontend.Services.Interface;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Frontend.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly HttpHelper _httpHelper;
        private readonly ILogger<PaymentMethodService> _logger;


        public PaymentMethodService(HttpHelper httpClient, ILogger<PaymentMethodService> logger)
        {
            _httpHelper = httpClient;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<PaymentMethodModel>>> GetPaymentPerPageAsync(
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
                var url = $"api/paymentmethods?{queryString}";

                _logger.LogInformation("🔵 Fetching payment methods from: {Url}", url);

                var response = await _httpHelper.GetAsync<PagedResponse<IEnumerable<PaymentMethodModel>>>(url);

                _logger.LogInformation("🟢 Received {Count} payment methods (Page {Page}/{TotalPages})",
                    response?.Data?.Count() ?? 0,
                    response?.PageNumber ?? 0,
                    response?.TotalPages ?? 0);

                return response ?? new PagedResponse<IEnumerable<PaymentMethodModel>>
                {
                    Data = Enumerable.Empty<PaymentMethodModel>(),
                    Success = false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔴 Error fetching payment methods: {Message}", ex.Message);
                return new PagedResponse<IEnumerable<PaymentMethodModel>>
                {
                    Data = Enumerable.Empty<PaymentMethodModel>(),
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        // get payment by id
        public async Task<PaymentMethodModel> GetPaymentByIdAsync(int id)
        {
            try
            {
                var url = $"api/PaymentMethods/{id}";
                _logger.LogInformation("🔵 Fetching payment method by ID from: {Url}", url);
                var response = await _httpHelper.GetAsync<ApiResponse<PaymentMethodModel>>(url);
                if (response != null)
                {
                    _logger.BeginScope("🟢 Received payment method: {PaymentMethod}", response.Data.PaymentName);
                }
                else
                {
                    _logger.LogWarning("⚠️ Payment method with ID {Id} not found.", id);
                }
                return response?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔴 Error fetching payment method by ID: {Message}", ex.Message);
                return null;
            }
        }

        // Create payment method
        public async Task<PaymentMethodModel> CreatePaymentAsync(PaymentMethodModel createPayments)
        {
            try
            {
                var httpResponse = await _httpHelper.PostAsync("api/PaymentMethods", createPayments);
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
                    throw new ArgumentException(apiError?.Message ?? "Payment Method name already exists.");
                }

                if (!httpResponse.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(apiError?.Message ?? $"API returned {httpResponse.StatusCode}");
                }

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodModel>>();
                _logger.LogInformation("🟢 Created payment method: {PaymentMethod}", result?.Data.PaymentName);
                return result?.Data!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔴 Error creating payment method: {Message}", ex.Message);
                throw;
            }
        }

        // Update Payment Method
        public async Task<PaymentMethodModel?> UpdatePaymentAsync(int id, PaymentMethodModel updatePayment)
        {
            try
            {
                var url = $"api/PaymentMethods/{id}";
                _logger.LogInformation("Update payment method by ID from: {Url}", url);

                var httpResponse = await _httpHelper.PutAsync(url, updatePayment);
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
                    throw new ArgumentException(apiError?.Message ?? "Payment Method name already exists.");
                }

                if (!httpResponse.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(apiError?.Message ?? $"API returned {httpResponse.StatusCode}");
                }

                var result = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<PaymentMethodModel>>();

                _logger.LogInformation("🟢 Updated payment method: {PaymentMethod}", result?.Data.PaymentName);

                return result?.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔴 Error updating payment method: {Message}", ex.Message);
                throw;
            }
        }

        // Delete Payment Method
        public async Task<bool> DeletePaymentAsync(int id)
        {
            try
            {
                var url = $"api/PaymentMethods/{id}";
                _logger.LogInformation("Delete payment method by ID from: {Url}", url);

                var httpResponse = await _httpHelper.DeleteAsync(url);

                if (!httpResponse.IsSuccessStatusCode)
                {
                    var errorMessage = await httpResponse.Content.ReadAsStringAsync();

                    _logger.LogError($"API Error Details (Status {httpResponse.StatusCode}): {errorMessage}");
                    return false;
                }
                return true;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error deleting Payment Method {Id}", id);
                return false;
            }
        }
    }
}
