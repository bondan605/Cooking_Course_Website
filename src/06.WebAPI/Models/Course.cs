namespace MyApp.WebAPI.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CoursePrice { get; set; }

        /// <summary>
        /// Timestamp kapan product ini dibuat
        /// Otomatis di-set ke UTC time saat object dibuat
        /// Di database akan menggunakan GETUTCDATE() sebagai default value
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Timestamp kapan product ini terakhir di-update
        /// Otomatis di-update setiap kali ada perubahan data
        /// Di-handle di ProductDbContext.SaveChangesAsync()
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Menandakan apakah category ini aktif (true) atau nonaktif (false)
        /// </summary>
        public bool IsActivated { get; set; } = true;

        public int CategoryId { get; set; }

        public virtual Category Category { get; set; } = null!;

        public virtual ICollection<CourseSchedule> CourseSchedule { get; set; } = new List<CourseSchedule>();
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<MyClass> MyClasses { get; set; } = new List<MyClass>();
    }
}
