using MyApp.WebAPI.Models;
using System.Security.Claims;

namespace MyApp.WebAPI.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(IEnumerable<Claim> claims);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

        string GenerateResetPasswordToken(User user);
    }
}
