using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public interface IAccountService
    {
        Task ForgotPasswordAsync(ForgotPasswordRequestDto emailRequest, string resetPasswordUrlBase);
        Task ResetPasswordAsync(ResetPasswordRequest resetRequest);
        Task<bool> ValidateResetPasswordTokenAsync(string token);
    }
}
