namespace MyApp.WebAPI.Models
{
    public class CourseSchedule
    {
        public int ScheduleId { get; set; }

        public DateTime ScheduleDate { get; set; }

        public int CourseId { get; set; }

        public virtual Course? Course { get; set; }
    }
}