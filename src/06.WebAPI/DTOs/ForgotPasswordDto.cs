using System.ComponentModel.DataAnnotations;

namespace MyApp.WebAPI.DTOs
{
    public class ForgotPasswordRequestDto
    {
        [Required(ErrorMessage = "Email wajib diisi.")]
        [EmailAddress(ErrorMessage = "Format email tidak valid.")]
        public string Email { get; set; }
    }

    public class ValidateTokenRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;
    }
}
