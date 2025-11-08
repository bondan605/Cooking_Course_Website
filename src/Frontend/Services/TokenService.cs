using Microsoft.JSInterop;
using System.Data;
using System.Security.Cryptography;

namespace Frontend.Services
{
    public interface ITokenService
    {
        Task<string?> GetAccessTokenAsync();
        Task<string?> GetRefreshTokenAsync();
        Task<string> GetUserRoleAsync();
        Task SaveTokensAsync(string accessToken, string refreshToken, string role, DateTime expiration);
        Task ClearTokensAsync();
        Task<bool> IsTokenExpiredAsync();
    }
    public class TokenService : ITokenService
    {
        private readonly IJSRuntime _jsRuntime;

        public TokenService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<string?> GetAccessTokenAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "accessToken");
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }


        public async Task<string?> GetRefreshTokenAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "refreshToken");
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public async Task<string?> GetUserRoleAsync()
        {
            try
            {
                return await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "userRole");
            }
            catch (InvalidOperationException) 
            {
                return null;
            }
        }

        public async Task SaveTokensAsync(string accessToken, string refreshToken, string role, DateTime expiration)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "accessToken", accessToken);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "refreshToken", refreshToken);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "userRole", role);
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "tokenExpiration", expiration);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving tokens: {ex.Message}");
            }
        }

        public async Task ClearTokensAsync()
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "accessToken");
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "refreshToken");
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "userRole");
                await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "tokenExpiration");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Clear tokens: {ex.Message}");
            }
        }

        public async Task<bool> IsTokenExpiredAsync()
        {
            var expirationTicks = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "tokenExpiration");
            if (string.IsNullOrEmpty(expirationTicks) || !long.TryParse(expirationTicks, out var ticks))
                return true;

            var expiration = new DateTime(ticks, DateTimeKind.Utc);
            return DateTime.UtcNow >= expiration;
        }
    }
}
