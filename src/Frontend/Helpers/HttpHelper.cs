using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components;
using Frontend.Services;
using Frontend.Models;


namespace Frontend.Helpers
{
    public class HttpHelper
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;
        private readonly NavigationManager _navigation;
        private readonly AuthenticationStateService AuthState;
        private readonly ITokenService TokenService;
        private readonly ILogger<HttpHelper> _logger;
        public HttpHelper(HttpClient http, IJSRuntime js, NavigationManager navigation, AuthenticationStateService authState, ITokenService tokenService, ILogger<HttpHelper> logger)
        {
            _http = http;
            _js = js;
            _navigation = navigation;
            AuthState = authState;
            TokenService = tokenService;
            _logger = logger;
        }

        // =============================
        // 🔹 Generic GET
        // =============================
        public async Task<T?> GetAsync<T>(string url, bool requireAuth = true)
        {
            _logger.LogInformation("➡️ HttpHelper.GetAsync called with URL: {Url}", url);

            var response = await SendAuthorizedRequestAsync(
                () => new HttpRequestMessage(HttpMethod.Get, url),
                requireAuth
            );

            _logger.LogInformation("⬅️ HttpHelper.GetAsync received response. Status Code: {StatusCode}", response?.StatusCode);
            if (response == null || !response.IsSuccessStatusCode)
                return default;

            return await response.Content.ReadFromJsonAsync<T>();
        }

        // =============================
        // 🔹 Generic POST (object → JSON)
        // =============================
        public async Task<HttpResponseMessage?> PostAsync(string url, object? body = null, bool requireAuth = true)
        {
            var response = await SendAuthorizedRequestAsync(() =>
            {
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                if (body != null)
                    request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
                return request;
            }, requireAuth);

            return response;
        }

        // =============================
        // 🔹 Generic PUT
        // =============================
        public async Task<HttpResponseMessage?> PutAsync(string url, object? body = null, bool requireAuth = true)
        {
            var response = await SendAuthorizedRequestAsync(() =>
            {
                var request = new HttpRequestMessage(HttpMethod.Put, url);
                if (body != null)
                    request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
                return request;
            }, requireAuth);

            return response;
        }

        // =============================
        // 🔹 Generic DELETE
        // =============================
        public async Task<HttpResponseMessage?> DeleteAsync(string url, bool requireAuth = true)
        {
            var response = await SendAuthorizedRequestAsync(
                () => new HttpRequestMessage(HttpMethod.Delete, url),
                requireAuth
            );
            return response;
        }

        // =============================
        // 🔹 Internal helper: Authorized Request
        // =============================
        private async Task<HttpResponseMessage?> SendAuthorizedRequestAsync(
            Func<HttpRequestMessage> requestFactory,
            bool requireAuth = true
        )
        {
            _logger.LogInformation("Preparing to send authorized request. RequireAuth: {RequireAuth}", requireAuth);
            string? token = null;

            if (requireAuth)
            {
                token = await _js.InvokeAsync<string>("localStorage.getItem", "accessToken");
                if (string.IsNullOrEmpty(token))
                {
                    _navigation.NavigateTo("/login", true);
                    return null;
                }
            }

            var request = requestFactory();

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _http.SendAsync(request);

            // Jika token expired → logout otomatis
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && requireAuth)
            {
                _logger.LogInformation("⛔ Token expired detected in HttpHelper");

                bool refreshSuccess = await TryRefreshAccessTokenAsync();

                if (refreshSuccess)
                {
                    // Retry request dengan token baru
                    var newToken = await _js.InvokeAsync<string>("localStorage.getItem", "accessToken");
                    
                    var retryRequest = requestFactory();

                    retryRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
                    var retryResponse = await _http.SendAsync(retryRequest);
                    if (retryResponse.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("✅ Retried request with refreshed token succeeded");
                        return retryResponse;
                    }   
                    _logger.LogWarning("❌ Retried request with refreshed token failed");
                }
                // Logout jika refresh token gagal atau retry gagal
                await _js.InvokeVoidAsync("localStorage.removeItem", "accessToken");
                await _js.InvokeVoidAsync("localStorage.removeItem", "refreshToken");
                await _js.InvokeVoidAsync("localStorage.removeItem", "tokenExpiration");
                await _js.InvokeVoidAsync("localStorage.removeItem", "userRole");

                AuthState.IsUserLoggedIn = false;
                _navigation.NavigateTo("/login", true);
                _logger.LogInformation("🔴 User logged out due to expired token");
                return null;
            }

            return response;
        }

        // =============================
        // 🔹 Internal helper: Akses Token Update
        // =============================
        public async Task<bool> TryRefreshAccessTokenAsync()
        {
            try
            {
                var refreshToken = await _js.InvokeAsync<string>("localStorage.getItem", "refreshToken");
                var oldToken = await _js.InvokeAsync<string>("localStorage.getItem", "accessToken");

                if (string.IsNullOrEmpty(refreshToken))
                    return false;

                _logger.LogInformation($"Refresh token: {refreshToken}");

                var refreshRequest = new HttpRequestMessage(HttpMethod.Post, "api/Auth/refresh")
                {
                    Content = JsonContent.Create(new { RefreshToken = refreshToken })
                };

                var response = await _http.SendAsync(refreshRequest);

                _logger.LogInformation($"Refresh response status: {(int)response.StatusCode} {response.StatusCode}"); 
                _logger.LogInformation($"Refresh response body: {await response.Content.ReadAsStringAsync()}");

                if (!response.IsSuccessStatusCode)
                    return false;
                
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

                if (result == null)
                    return false;

                _logger.LogInformation($"🟡 Old access token: {oldToken}");
                _logger.LogInformation($"🟢 New access token: {result.AccessToken}");

                await TokenService.SaveTokensAsync(
                    result.AccessToken,
                    result.RefreshToken,
                    result.Role,
                    result.Expiration
                );

                Console.WriteLine("✅ Access token berhasil direfresh otomatis");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error refreshing access token: {ex.Message}");
                return false;
            }

        }
    }
}
