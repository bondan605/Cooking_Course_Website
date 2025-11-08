using Frontend.Helpers;
using Frontend.Models;
using System.Net.Http.Json;

namespace Frontend.Services
{
    public class CheckoutSecureService
    {
        private readonly HttpHelper _httpHelper;
        private readonly ILogger<CheckoutSecureService> _logger;

        public CheckoutSecureService(HttpHelper httpHelper, ILogger<CheckoutSecureService> logger)
        {
            _httpHelper = httpHelper;
            _logger = logger;
        }

        // 🔹 Get all cart items
        public async Task<ApiResponse<CartResponse>?> GetCartAsync()
        {
            try
            {
                return await _httpHelper.GetAsync<ApiResponse<CartResponse>>("api/Checkout/cart");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cart");
                return new ApiResponse<CartResponse> { Success = false, Message = ex.Message };
            }
        }

        // 🔹 Update selected items (batch)
        public async Task<bool> UpdateCartSelectionAsync(List<UpdateCartSelectionDto> payload)
        {
            try
            {
                var response = await _httpHelper.PutAsync("api/Checkout/cart/select/batch", payload);
                return response != null && response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating cart selection");
                return false;
            }
        }

        public async Task<List<CartItemDto>> GetCartItemsAsync()
        {
            var result = await _httpHelper.GetAsync<ApiResponse<CartResponse>>("api/Checkout/cart");

            if (result?.Success == true && result.Data != null)
                return result.Data.Carts;

            return new List<CartItemDto>();
        }


        // 🔹 Remove item
        public async Task<bool> RemoveCartItemAsync(int cartId)
        {
            try
            {
                var response = await _httpHelper.DeleteAsync($"api/Checkout/cart/{cartId}");
                return response != null && response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting cart item {CartId}", cartId);
                return false;
            }
        }

        // 🔹 Checkout selected items
        public async Task<ApiResponse<object>?> CheckoutAsync(CheckoutDto checkoutDto)
        {
            try
            {
                var response = await _httpHelper.PostAsync("api/Checkout/checkout", checkoutDto);
                if (response == null) return null;

                return await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during checkout");
                return new ApiResponse<object> { Success = false, Message = ex.Message };
            }
        }

        public async Task<List<InvoiceItem>> GetInvoicesAsync()
        {
            var resp = await _httpHelper.GetAsync<ApiResponse<List<InvoiceItem>>>("api/Checkout/invoice");
            return resp?.Data ?? new List<InvoiceItem>();
        }

        public async Task<ApiResponse<List<InvoiceDetailDto>>> GetInvoiceDetailAsync(int invoiceId)
        {
            var response = await _httpHelper.GetAsync<ApiResponse<List<InvoiceDetailDto>>>($"api/Checkout/invoice/detail/{invoiceId}", requireAuth: true);
            return response ?? new ApiResponse<List<InvoiceDetailDto>> { Success = false, Message = "No response from server" };
        }



    }
}
