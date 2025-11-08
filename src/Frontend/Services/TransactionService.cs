using Frontend.Models;
using Frontend.Services.Interface;
using System.Net.Http.Json;
using System.Text.Json;

namespace Frontend.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(HttpClient httpClient, ILogger<TransactionService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // ==================== GET ALL TRANSACTIONS ====================
        public async Task<List<TransactionModel>> GetAllAsync()
        {
            _logger.LogInformation("🔵 [TransactionService] Fetching all transactions from API...");

            try
            {
                var apiResponse = await _httpClient.GetFromJsonAsync<ApiResponse<List<TransactionModel>>>("api/checkout/invoice");

                if (apiResponse != null && apiResponse.Success && apiResponse.Data != null)
                {
                    _logger.LogInformation("🟢 [TransactionService] Successfully retrieved {Count} transactions.", apiResponse.Data.Count);
                    return apiResponse.Data;
                }

                _logger.LogWarning("⚠️ [TransactionService] API response is null or unsuccessful.");
                return new List<TransactionModel>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] HTTP error while fetching transactions.");
                return new List<TransactionModel>();
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] JSON parsing error while fetching transactions.");
                return new List<TransactionModel>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] Unexpected error while fetching transactions.");
                return new List<TransactionModel>();
            }
        }

        // ==================== GET DETAIL TRANSACTION ====================
        public async Task<TransactionModel?> GetDetailAsync(int invoiceId)
        {
            _logger.LogInformation("🔵 [TransactionService] Fetching transaction detail for InvoiceId: {InvoiceId}", invoiceId);

            try
            {
                var response = await _httpClient.GetAsync($"api/checkout/invoice/detail/{invoiceId}");
                _logger.LogInformation("📡 [TransactionService] API Response Status: {StatusCode}", response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("⚠️ [TransactionService] API returned non-success status code: {StatusCode}", response.StatusCode);
                    return null;
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("📦 [TransactionService] Raw JSON response: {JsonString}", jsonString);

                using var document = JsonDocument.Parse(jsonString);
                var root = document.RootElement;

                if (!root.TryGetProperty("data", out var dataArray))
                {
                    _logger.LogWarning("⚠️ [TransactionService] 'data' field not found in API response.");
                    return null;
                }

                if (dataArray.GetArrayLength() == 0)
                {
                    _logger.LogWarning("⚠️ [TransactionService] Empty data array returned for InvoiceId: {InvoiceId}", invoiceId);
                    return null;
                }

                var first = dataArray[0];
                var transaction = new TransactionModel
                {
                    InvoiceId = first.GetProperty("invoiceId").GetInt32(),
                    InvoiceDate = first.GetProperty("invoiceDate").GetDateTime(),
                    TotalPaid = first.GetProperty("totalPaid").GetDecimal(),
                    ItemCount = dataArray.GetArrayLength(),
                    UserId = first.TryGetProperty("userId", out var uid) ? uid.GetInt32() : 0,
                    Username = first.TryGetProperty("username", out var uname) ? uname.GetString() ?? "" : "",
                    Items = new List<CourseModel>()
                };

                // Loop isi data (semua course)
                foreach (var item in dataArray.EnumerateArray())
                {
                    var course = new CourseModel
                    {
                        CourseName = item.GetProperty("courseName").GetString() ?? "",
                        CategoryName = item.GetProperty("category").GetString() ?? "",
                        CoursePrice = item.GetProperty("price").GetDecimal(),
                        Quantity = 1,
                        ScheduleDates = new List<DateTime>
                        {
                            item.GetProperty("schedule").GetDateTime()
                        }
                    };

                    transaction.Items.Add(course);
                }

                _logger.LogInformation("🟢 [TransactionService] Successfully retrieved transaction detail for InvoiceId: {InvoiceId}", invoiceId);
                return transaction;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] HTTP error while fetching detail for InvoiceId: {InvoiceId}", invoiceId);
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] JSON parsing error while processing InvoiceId: {InvoiceId}", invoiceId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ [TransactionService] Unexpected error while fetching detail for InvoiceId: {InvoiceId}", invoiceId);
                return null;
            }
        }
    }
}
