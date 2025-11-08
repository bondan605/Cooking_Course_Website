using System.ComponentModel.DataAnnotations;
namespace Frontend.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public int UserRoleId { get; set; }
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UserCreateModel
    {
        [Required(ErrorMessage = "Username wajib diisi")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi")]
        [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password harus mengandung minimal 1 huruf kapital, 1 huruf kecil, 1 angka, dan 1 simbol.")] 
        public string Password { get; set; } = string.Empty;
       
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email tidak boleh kosong")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        public string Email { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public int? UserRoleId { get; set; }
    }

    public class UserUpdateModel
    {
        public string Username { get; set; } = string.Empty;

        [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password harus mengandung minimal 1 huruf kapital, 1 huruf kecil, 1 angka, dan 1 simbol.")]
        public string? Password { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public int? UserRoleId { get; set; }
    }
}
