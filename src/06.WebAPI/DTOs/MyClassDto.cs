namespace MyApp.WebAPI.DTOs
{
    public class MyClassDto
    {
        public string CourseName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public DateTime ScheduleDate { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}
