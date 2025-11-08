using Frontend.Models;
using Microsoft.Extensions.Logging;

namespace Frontend.Services
{
    public interface IForgotPasswordService
    {
        Task<ApiResponse<EmailConfirmationModel>> SendForgotPasswordEmailAsync(EmailConfirmationModel emaiRequest);
        Task<bool> ValidateResetPasswordTokenAsync(ValidateTokenResetPassRequestModel validateTokenReset);
        Task<ApiResponse<ForgotPasswordModel>> ResetPasswordAsync(ForgotPasswordModel forgotPasswordRequest);
    }
    public class ForgotPasswordService : IForgotPasswordService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ForgotPasswordService> _logger;

        public ForgotPasswordService(HttpClient httpClient, ILogger<ForgotPasswordService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // sent email for forgot password use try catch 
        public async Task<ApiResponse<EmailConfirmationModel>> SendForgotPasswordEmailAsync(EmailConfirmationModel emailRequest)
        {
            var responseWrapper = new ApiResponse<EmailConfirmationModel>();
            try
            {
                _logger.LogInformation("Sending forgot password email to: {Email}", emailRequest.Email);

                var response = await _httpClient.PostAsJsonAsync("api/ForgotPassword/forgot-password", emailRequest);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<EmailConfirmationModel>>();
                    if(result != null)
                    {
                        _logger.LogInformation("Forgot password email sent successfully to: {Email}", emailRequest.Email);
                        return result;          
                    }
                    else
                    {
                        _logger.LogWarning("Response kosong for forgot password email to: {Email}", emailRequest.Email);
                        responseWrapper.Success = false;
                        responseWrapper.Message = "Response kosong dari server.";
                        return null;
                    }
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("Email tidak terdaftar: {Email}", emailRequest.Email);
                    responseWrapper.Success = false;
                    responseWrapper.Message = $"Email '{emailRequest.Email}' tidak ditemukan.";
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    _logger.LogWarning("Akun dengan email ini: {Email} tidak aktif", emailRequest.Email);
                    responseWrapper.Success = false;
                    responseWrapper.Message = $"Akun dengan Email '{emailRequest.Email}' tidak aktif.";
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send forgot password email. Status: {Status}, Details: {Details}", response.StatusCode, errorContent);

                    responseWrapper.Success = false;
                    responseWrapper.Message = "Failed to send reset password email.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error while sending forgot password email to: {Email}", emailRequest.Email);
                responseWrapper.Success = false;
                responseWrapper.Message = "Unable to reach the server. Please try again later.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while sending forgot password email to: {Email}", emailRequest.Email);
                responseWrapper.Success = false;
                responseWrapper.Message = "An unexpected error occurred.";
            }
            return responseWrapper;
        }

        public async Task<bool> ValidateResetPasswordTokenAsync(ValidateTokenResetPassRequestModel validateTokenReset)
        {
            try
            {
                _logger.LogInformation("Validating reset password token.");
                var response = await _httpClient.PostAsJsonAsync("api/ForgotPassword/validate-reset-token", validateTokenReset);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Reset password token is valid.");
                    return true;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    // Token tidak valid, kedaluwarsa, atau dibatalkan (API mengembalikan 400 Bad Request)
                    var errorResponse = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                    _logger.LogWarning("Token validation failed: {Message}", errorResponse?.Message);
                    return false;
                }
                else
                {
                    var content = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Token validation failed with status {Status}: {Content}", response.StatusCode, content);
                    // Lempar exception agar OnInitializedAsync bisa menangkap dan mengarahkan ke halaman error umum.
                    throw new Exception($"Validation API returned status {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Network error during token validation.");
                throw new Exception("Gagal terhubung ke server. Silakan coba lagi.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during token validation.");
                throw;
            }
        }

        public async Task<ApiResponse<ForgotPasswordModel>> ResetPasswordAsync(ForgotPasswordModel forgotPassword)
        {
            try
            {
                _logger.LogInformation("Memulai Reset Password!");

                var response = await _httpClient.PostAsJsonAsync("api/ForgotPassword/reset-password", forgotPassword);

                if (response.IsSuccessStatusCode) 
                { 
                    _logger.BeginScope("Reset Password Berhasil!");
                    var result = await response.Content.ReadFromJsonAsync<ApiResponse<ForgotPasswordModel>>();
                    return result ?? new ApiResponse<ForgotPasswordModel> { Success = true, Message = "Password berhasil direset." };
                }
                else
                {
                    _logger.LogWarning("Reset Password Gagal dengan Status: {Status}", response.StatusCode);
                    var errorContent = await response.Content.ReadFromJsonAsync<ApiResponse<ForgotPasswordModel>>();

                    if(response.StatusCode == System.Net.HttpStatusCode.BadRequest && errorContent != null)
                    {
                        _logger.LogWarning("Detail Error: {Details}", errorContent);
                        return errorContent ?? new ApiResponse<ForgotPasswordModel> { Success = false, Message = "Gagal mereset password." };
                    }
                    else
                    {
                        _logger.LogError("Reset Password Gagal dengan Status: {Status}, Detail: {Details}", response.StatusCode, errorContent);
                        return new ApiResponse<ForgotPasswordModel> 
                        { 
                            Success = false, 
                            Message = "Gagal mereset password.", 
                            Errors = errorContent 
                        };
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request error during password reset.");
                return new ApiResponse<ForgotPasswordModel>
                {
                    Success = false,
                    Message = "Tidak dapat terhubung ke server. Silakan coba lagi nanti."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during password reset.");
                return new ApiResponse<ForgotPasswordModel>
                {
                    Success = false,
                    Message = "Terjadi kesalahan tak terduga."
                };
            }
        }


    }
}
