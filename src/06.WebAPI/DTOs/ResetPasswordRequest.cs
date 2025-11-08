using System.ComponentModel.DataAnnotations;

namespace MyApp.WebAPI.DTOs
{
    public class ResetPasswordRequest
    {
        [Required(ErrorMessage = "Token harus disertakan.")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password baru harus diisi.")]
        [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konfirmasi password harus diisi.")]
        [Compare("NewPassword", ErrorMessage = "Password baru dan konfirmasi password tidak cocok.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
