using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Threading.Tasks;
using BCrypt.Net;
using System.ComponentModel.DataAnnotations;

namespace MyApp.WebAPI.Services
{
    public class AccountService : IAccountService
    {
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AccountService> _logger;
        private readonly ApplicationDbContext _context;

        public AccountService(ITokenService tokenService, IEmailService emailService, IConfiguration configuration, ILogger<AccountService> logger, ApplicationDbContext context)
        {
            _tokenService = tokenService;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
            _context = context;
        }

        private async Task<User?> GetUserByEmailAsync(string email)
        {
            // Contoh simulasi:
            //if (email.Equals("faisalramadhan733@gmail.com", StringComparison.OrdinalIgnoreCase))
            //{
            //    return await Task.FromResult(new User
            //    {
            //        Id = 1,
            //        Email = "faisalramadhan733@gmail.com",
            //        Username = "testuser",
            //        IsActivated = true
            //    });
            //}
            //return await Task.FromResult<User?>(null); // Email tidak terdaftar
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            return user;
        }


        // Method untuk mengirim email reset password
        public async Task ForgotPasswordAsync(ForgotPasswordRequestDto emailRequest, string resetPasswordUrlBase)
        {
            // 1. Validasi email terdaftar (menggunakan simulasi DB)
            var user = await GetUserByEmailAsync(emailRequest.Email);

            if (user == null)
            {
                _logger.LogWarning("Password reset requested for non-existent email: {Email}", emailRequest.Email);
                throw new ArgumentException("Email tidak terdaftar.", nameof(emailRequest.Email)); // Berhenti tanpa mengirim email
            }

            if (!user.IsActivated)
            {
                _logger.LogWarning("Password reset requested for inactive email: {Email}", emailRequest.Email);
                // Melempar Exception jika user tidak aktif
                throw new UnauthorizedAccessException("Akun belum diaktifkan atau dinonaktifkan.");
            }

            // 1. Pembatalan Token Lama (Penting untuk Keamanan Multi-Klik)
            // Hapus SEMUA token reset password yang terkait dengan User ini dari database.
            // Ini memastikan hanya token terbaru yang valid.
            var existingTokens = await _context.PasswordResetTokens
                .Where(t => t.UserId == user.Id)
                .ToListAsync();

            _context.PasswordResetTokens.RemoveRange(existingTokens);


            // 2. Generate Reset Password Token Baru (JWT)
            var resetToken = _tokenService.GenerateResetPasswordToken(user);
            var expiryMinutes = 30;

            // 3. Buat dan Simpan Token Baru ke Database
            var newToken = new PasswordResetToken
            {
                UserId = user.Id,
                Token = resetToken,
                ExpiredAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
            };

            await _context.PasswordResetTokens.AddAsync(newToken);
            await _context.SaveChangesAsync(); // Simpan penghapusan token lama dan penambahan token baru


            // Encode token dan email untuk URL
            var encodedToken = Uri.EscapeDataString(resetToken);
            var encodedEmail = Uri.EscapeDataString(user.Email);

            // URL halaman change password pada Frontend/Client
            var changePasswordLink = $"{resetPasswordUrlBase}?token={encodedToken}&email={encodedEmail}";

            // 3. Kirim Email
            var emailSubject = "Permintaan Reset Password - " + _configuration["ClientSettings:AppName"];

            var emailBody = $@"
                <html>
                <body>
                    <p>Halo <strong style='font-weight: bold;'>{user.Username}!</strong>,</p>
                    <p>Kami menerima permintaan untuk mereset kata sandi akun Anda. Silakan klik tautan di bawah ini untuk masuk ke halaman ubah kata sandi:</p>
                    <p style='padding: 15px 0;'><a href='{changePasswordLink}' style='padding: 10px 20px; background-color: #fabc1d; color: #5b4947; text-decoration: none; border-radius: 5px; font-weight: bold; '>Reset Password</a></p>
                    <p>Tautan ini bersifat rahasia dan akan kedaluwarsa dalam **30 menit**.</p>
                    <p>Jika Anda tidak merasa meminta reset kata sandi, Anda dapat mengabaikan email ini.</p>
                    <p>Terima kasih,<br>{_configuration["ClientSettings:AppName"]} Team</p>
                </body>
                </html>";

            try
            {
                await _emailService.SendEmailAsync(user.Email, emailSubject, emailBody);
                _logger.LogInformation("Password reset email sent successfully to {Email}", user.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gagal mengirim email reset password ke {Email}.", user.Email);
                // Lempar InvalidOperationException agar ditangkap oleh Controller/Middleware
                throw new InvalidOperationException("Gagal mengirim email reset password. Silakan coba lagi nanti.");
            }
        }

        public async Task<bool> ValidateResetPasswordTokenAsync(string token)
        {
            // 1. Validasi Token
            var resetTokenEntity = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.Token == token);

            if (resetTokenEntity == null)
            {
                // Token tidak ditemukan (sudah digunakan, dibatalkan, atau salah)
                return false;
            }

            // 2. Cek Kedaluwarsa
            if (resetTokenEntity.ExpiredAt < DateTime.UtcNow)
            {
                return false;
            }

            return true;
        }


        // Method untuk mereset password
        public async Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            // 1. Validasi Token dan User
            // Hanya mencari token, tidak perlu email karena email bisa divalidasi dari Token (jika diperlukan)
            // atau kita hanya mengandalkan Token sebagai kunci utama.

            var resetTokenEntity = await _context.PasswordResetTokens
                // Wajib di-include user agar bisa diakses
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == request.Token);

            if (resetTokenEntity == null)
            {
                // Respons keamanan: Hindari memberitahu klien apakah token salah atau tidak terdaftar
                throw new UnauthorizedAccessException("Permintaan reset password tidak valid.");
            }

            // 2. Cek Kedaluwarsa
            if (resetTokenEntity.ExpiredAt < DateTime.UtcNow)
            {
                // Token sudah expired, hapus dari DB
                _context.PasswordResetTokens.Remove(resetTokenEntity);
                await _context.SaveChangesAsync();
                throw new UnauthorizedAccessException("Tautan reset password sudah kedaluwarsa. Silakan minta yang baru.");
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                throw new ValidationException("Password baru dan konfirmasi password tidak cocok.");
            }


            // 3. Update Password dan Hapus Token
            var user = resetTokenEntity.User;

            // Hash password baru menggunakan BCrypt
            user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            // Hapus token dari DB agar tidak bisa digunakan lagi
            _context.PasswordResetTokens.Remove(resetTokenEntity);

            _context.Users.Update(user); // Simpan password baru
            await _context.SaveChangesAsync();

            _logger.LogInformation("User {UserId} password reset successfully. Token revoked.", user.Id);

        }
    }
}
