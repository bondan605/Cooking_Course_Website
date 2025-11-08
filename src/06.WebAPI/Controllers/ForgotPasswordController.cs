using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using System.ComponentModel.DataAnnotations;

namespace MyApp.WebAPI.Controllers
{
    [ApiController] // Attribute yang mengaktifkan automatic model validation dan API-specific behaviors
    [Route("api/[controller]")]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<ForgotPasswordController> _logger;
        private readonly IConfiguration _configuration;

        public ForgotPasswordController(IAccountService accountService, IConfiguration configuration, ILogger<ForgotPasswordController> logger)
        {
            _accountService = accountService;
            _configuration = configuration;
            _logger = logger;
        }


        [HttpPost("forgot-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<object>>> ForgotPassword([FromBody] ForgotPasswordRequestDto emailRequest)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<object>.ErrorResult("Data yang dikirim tidak valid.", errors));
            }

            // Ambil Client URL dari konfigurasi
            var clientUrl = _configuration["ClientSettings:ResetPasswordUrlBase"];

            if (string.IsNullOrEmpty(clientUrl))
            {
                _logger.LogError("ClientSettings:ResetPasswordUrlBase belum dikonfigurasi.");
                // Biarkan middleware menangkapnya atau lempar exception
                throw new InvalidOperationException("Konfigurasi URL reset password client tidak ditemukan.");
            }

            try
            {
                await _accountService.ForgotPasswordAsync(emailRequest, clientUrl);

                // Respons keamanan: Selalu kirim respons sukses (200 OK) 
                // terlepas dari apakah email ditemukan atau tidak untuk mencegah enumerasi email.
                var message = "Jika email terdaftar, tautan untuk mereset kata sandi telah dikirim ke email Anda.";
                return Ok(ApiResponse<object>.SuccessResult(null!, message));
            }
            catch (ArgumentException ex) when (ex.ParamName == nameof(emailRequest.Email))
            {
                // Menangkap error 'Email tidak terdaftar'
                _logger.LogWarning("Forgot Password Gagal (400): Email tidak terdaftar : {Message}", ex.Message);
                return NotFound(ApiResponse<object>.ErrorResult(ex.Message)); // Mengembalikan 400 Bad Request
            }
            catch (UnauthorizedAccessException ex)
            {
                // Akun belum aktif → 403 Forbidden
                _logger.LogWarning("Akun tidak aktif: {Message}", ex.Message);
                return StatusCode(StatusCodes.Status403Forbidden,
                    ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                // Menangkap exception spesifik (misalnya kegagalan kirim email) dari Service
                _logger.LogWarning("Gagal mengirim email : {Message}", ex.Message);
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
        }


        // reset-password
        [HttpPost("reset-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<object>>> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            // Note: ModelState.IsValid akan secara otomatis menjalankan validasi [Required] dan [Compare]
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<object>.ErrorResult("Data yang dikirim tidak valid.", errors));
            }

            try
            {
                await _accountService.ResetPasswordAsync(request);
                var message = "Kata sandi berhasil direset. Anda sekarang dapat login dengan kata sandi baru Anda.";
                return Ok(ApiResponse<object>.SuccessResult(null!, message));
            }
            catch (UnauthorizedAccessException ex)
            {
                // Token tidak valid/expired
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (ValidationException ex)
            {
                // Jika Anda menambahkan validasi khusus di service
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during password reset.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.ErrorResult("Terjadi kesalahan saat memproses reset password."));
            }
        }


        [HttpPost("validate-reset-token")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<bool>>> ValidateResetToken([FromBody] ValidateTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<bool>.ErrorResult("Data permintaan tidak lengkap."));
            }

            try
            {
                var isValid = await _accountService.ValidateResetPasswordTokenAsync(request.Token);

                if (isValid)
                {
                    return Ok(ApiResponse<bool>.SuccessResult(true, "Token valid."));
                }
                else
                {
                    // Mengirim 400 atau 401 jika tidak valid, untuk ditangkap di frontend
                    return BadRequest(ApiResponse<bool>.ErrorResult("Tautan tidak valid atau sudah kedaluwarsa."));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during token validation.");
                return StatusCode(StatusCodes.Status500InternalServerError,
                    ApiResponse<bool>.ErrorResult("Terjadi kesalahan server saat validasi."));
            }
        }
    }
}
