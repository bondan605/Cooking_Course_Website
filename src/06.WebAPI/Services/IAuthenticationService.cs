using MyApp.WebAPI.Models;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IAuthenticationService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<bool> ConfirmEmailAsync(string token);

        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request);
        Task<bool> RevokeTokenAsync(string refreshToken);
    }
}