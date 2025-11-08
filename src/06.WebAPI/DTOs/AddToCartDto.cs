namespace MyApp.WebAPI.DTOs
{
    public class AddToCartDto
    {
        public int CourseId { get; set; }

        public int ScheduleId { get; set; }

        public bool IsSelected { get; set; }
    }
}
