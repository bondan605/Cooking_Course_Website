using System.Net.Http.Headers;
using Frontend.Services;

namespace Frontend.Handlers
{
    public class AuthorizationHeaderHandler : DelegatingHandler
    {
        private readonly ITokenService _tokenService;

        public AuthorizationHeaderHandler(ITokenService tokenService)
        {
            // Inject ITokenService untuk mendapatkan token
            _tokenService = tokenService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // 1. Ambil Access Token dari TokenService
            // Pastikan Anda memanggil GetAccessTokenAsync() yang benar di TokenService
            var token = await _tokenService.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                // 2. Tambahkan token ke header Authorization
                // Format: "Bearer {token}"
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            // 3. Lanjutkan permintaan ke API
            return await base.SendAsync(request, cancellationToken);
        }
    }
}