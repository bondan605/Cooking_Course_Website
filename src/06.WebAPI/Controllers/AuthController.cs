using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthenticationService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthenticationService authService, ILogger<AuthController> logger, IConfiguration configuration)
        {
            _authService = authService;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// Register user baru (default role = USER)
        /// </summary>
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Terjadi kesalahan saat registrasi.");
                return StatusCode(500, new { message = "Terjadi kesalahan pada server." });
            }
        }

        /// <summary>
        /// Konfirmasi email user dari link verifikasi
        /// </summary>
        [HttpGet("confirm-email")]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmEmail([FromQuery] string token)
        {
            var result = await _authService.ConfirmEmailAsync(token);

            if (!result)
                return BadRequest(new { message = "Token tidak valid atau sudah kadaluarsa." });

            var successUrl = _configuration["ClientSettings:FrontendUrl"] ?? "http://soup.com";
            return Redirect($"{successUrl}/success-confirmation");
        }


        /// <summary>
        /// Login user dan dapatkan access token + refresh token
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                if (response == null)
                    return Unauthorized(new { message = "Invalid email or password." });

                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Refresh access token menggunakan refresh token lama
        /// </summary>
        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var response = await _authService.RefreshTokenAsync(request);
            if (response == null)
            {
                _logger.LogError("Failed to refresh token with provided refresh token: {RefreshToken}", request.RefreshToken);
                return Unauthorized(new { message = "Invalid or expired refresh token." });
            }

            _logger.LogInformation("? Successfully refreshed token for refresh token: {RefreshToken}", request.RefreshToken);
            return Ok(response);
        }

        /// <summary>
        /// Logout user (revoke refresh token)
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequest(new { message = "Refresh token harus disertakan." });

            var success = await _authService.RevokeTokenAsync(request.RefreshToken);

            if (!success)
                return NotFound(new { message = "Refresh token tidak ditemukan, sudah direvoke, atau sudah expired." });

            return Ok(new { message = "Logout berhasil. Refresh token telah direvoke." });
        }
    }
}
