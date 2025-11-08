namespace MyApp.WebAPI.Models
{
    public class Cart
    {
        public int CartId { get; set; }

        public int CourseId { get; set; }

        public int CategoryId { get; set; }

        public int UserId { get; set; }

        public int? ScheduleId { get; set; }
        public int? InvoiceId { get; set; }

        public bool IsSelected { get; set; } = false;

        public virtual Course? Course { get; set; }
        public virtual Category? Category { get; set; }
        public virtual CourseSchedule? CourseSchedule { get; set; }
        public virtual User? User { get; set; }
        public virtual Invoice? Invoice { get; set; }
    }
}