namespace MyApp.WebAPI.Models
{
    public class EmailVerification
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string Token { get; set; } = Guid.NewGuid().ToString();
        public DateTime ExpiresAt { get; set; } = DateTime.UtcNow.AddDays(1);
        public bool IsUsed { get; set; } = false;

        public User User { get; set; } = null!;
    }
}
