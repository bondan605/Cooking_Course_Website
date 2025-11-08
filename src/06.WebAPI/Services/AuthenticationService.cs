using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MyApp.WebAPI.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;

        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthenticationService> _logger;

        public AuthenticationService(
            ApplicationDbContext context,
            ITokenService tokenService,
            IEmailService emailService,
            IConfiguration configuration,
            ILogger<AuthenticationService> logger)
        {
            _context = context;
            _tokenService = tokenService;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }


        // REGISTER
        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var existingUserByUsername = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => EF.Functions.Like(u.Username.Trim(), request.Username.Trim()));

            if (existingUserByUsername != null)
            {
                _logger.LogWarning("Username '{Username}' sudah ada.", existingUserByUsername.Username);
                throw new ArgumentException($"Username '{existingUserByUsername.Username}' sudah ada.");
            }

            var existingUserByEmail = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => EF.Functions.Like(u.Email.Trim(), request.Email.Trim()));

            if (existingUserByEmail != null)
            {
                _logger.LogWarning("Email '{Email}' sudah ada.", existingUserByEmail.Email);
                throw new ArgumentException($"Email '{existingUserByEmail.Email}' sudah ada.");
            }

            

            var userRole = await _context.UserRoles.FirstOrDefaultAsync(r => r.Role == "USER");
            if (userRole == null) return null;

            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                IsActivated = false,
                UserRoleId = userRole.Id
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Buat token verifikasi
            var verification = new EmailVerification
            {
                UserId = user.Id,
                Token = Guid.NewGuid().ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(1)
            };

            _context.EmailVerifications.Add(verification);
            await _context.SaveChangesAsync();

            // Kirim email verifikasi
            var confirmUrlBase = _configuration["ClientSettings:ApiBaseUrl"] ?? "http://api.soup.com:5000";
            var confirmLink = $"{confirmUrlBase}/api/Auth/confirm-email?token={verification.Token}";

            string emailBody = $@"
        <p>Hai <strong>{user.Username}</strong>!</p>
        <p>Kami senang Anda bisa memulai. Pertama, Anda perlu mengonfirmasi akun Anda.</p>
        <p><a href='{confirmLink}' 
            style='background-color:#FABC1D;color:#5B4947;
                   padding:10px 20px;border-radius:6px;
                   text-decoration:none;font-weight:bold;'>
            Konfirmasi Akun
        </a></p>
        <p>Link ini berlaku selama 24 jam.</p>";

            await _emailService.SendEmailAsync(user.Email, "Verifikasi Akun", emailBody);

            return new AuthResponse
            {
                AccessToken = string.Empty,
                RefreshToken = string.Empty,
                Expiration = DateTime.UtcNow,
                Role = userRole.Role
            };
        }

        public async Task<bool> ConfirmEmailAsync(string token)
        {
            var verification = await _context.EmailVerifications
                .Include(v => v.User)
                .FirstOrDefaultAsync(v => v.Token == token && v.ExpiresAt > DateTime.UtcNow);

            if (verification == null || verification.User == null)
                return false;

            verification.User.IsActivated = true;
            _context.EmailVerifications.Remove(verification); // hapus token biar 1x pakai
            await _context.SaveChangesAsync();

            return true;
        }



        // LOGIN
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return null;

            if (!user.IsActivated)
                throw new UnauthorizedAccessException("Akun belum diverifikasi. Silakan periksa email Anda.");

            return await GenerateTokensAsync(user);
        }

        // =============================
        // ? REFRESH TOKEN 
        // =============================
        public async Task<AuthResponse?> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(r => r.User)
                .ThenInclude(u => u.UserRole)
                .FirstOrDefaultAsync(r => r.Token == request.RefreshToken);

            // 1 Validasi token refresh
            if (refreshToken == null || refreshToken.IsRevoked)
                return null;

            // 2 Cek apakah token refresh sudah kedaluwarsa
            if (refreshToken.ExpiresAt < DateTime.UtcNow)
                return null;

            // 3 Buat access token baru tanpa membuat refresh token baru
            var user = refreshToken.User;
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.UserRole.Role)
            };

            var newAccessToken = _tokenService.GenerateAccessToken(claims);
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(newAccessToken);

            // 4?? Kembalikan access token baru, tapi refresh token lama tetap digunakan
            return new AuthResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = refreshToken.Token, // tidak berubah
                Expiration = jwt.ValidTo,
                Role = user.UserRole.Role
            };
        }


        // LOGOUT
        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshToken);
            if (token == null) return false;

            token.IsRevoked = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // Helper
        private async Task<AuthResponse> GenerateTokensAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.UserRole.Role)
            };

            var accessToken = _tokenService.GenerateAccessToken(claims);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Simpan refresh token ke DB
            var newRefreshToken = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                CreatedAt = DateTime.UtcNow
            };

            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            var jwtToken = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Expiration = jwtToken.ValidTo,
                Role = user.UserRole.Role
            };
        }
    }
}
