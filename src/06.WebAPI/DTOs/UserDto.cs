namespace MyApp.WebAPI.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public int UserRoleId { get; set; } // ID Role (Foreign Key)
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public string ConfirmPassword { get; set; } = string.Empty;

        public int? UserRoleId { get; set; }
    }

    public class UpdateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsActivated { get; set; }

        public int? UserRoleId { get; set; }
    }


}
