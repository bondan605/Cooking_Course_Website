namespace MyApp.WebAPI.Models
{
    public class MyClass
    {
        public int MyClassId { get; set; }

        public int UserId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public virtual User? User { get; set; }

        public virtual Course? Course { get; set; }

        public int? CourseScheduleId { get; set; }
        public CourseSchedule CourseSchedule { get; set; } = null!;
    }
}