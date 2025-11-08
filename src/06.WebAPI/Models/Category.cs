namespace MyApp.WebAPI.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp kapan category ini terakhir di-update
        /// Otomatis di-update setiap kali ada perubahan data
        /// Di-handle di ProductDbContext.SaveChangesAsync()
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Menandakan apakah category ini aktif (true) atau nonaktif (false)
        /// </summary>
        public bool IsActivated { get; set; } = true;

        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
