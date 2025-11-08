using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace Frontend.Models
{
    public class ForgotPasswordModel
    {
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password baru harus diisi.")]
        [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password harus mengandung minimal 1 huruf kapital, 1 huruf kecil, 1 angka, dan 1 simbol.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi password harus diisi.")]
        [Compare("NewPassword", ErrorMessage = "New Password da Konfirmasi Password tidak sama.")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class EmailConfirmationModel
    {
        private const string AllowedDomainRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        [Required(ErrorMessage = "Email tidak boleh kosong")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        [MaxLength(254, ErrorMessage = "Email terlalu panjang, maksimal 254 karakter")]
        [RegularExpression(AllowedDomainRegex, ErrorMessage = "Domain email harus valid.")]
        public string Email { get; set; } = string.Empty;
    }

    public class ValidateTokenResetPassRequestModel
    {
        public string Token { get; set; } = string.Empty;
    }
}
