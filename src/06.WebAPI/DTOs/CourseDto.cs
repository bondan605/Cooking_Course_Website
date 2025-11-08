namespace MyApp.WebAPI.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CoursePrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<ScheduleDto> Schedule { get; set; } = new();

    }

    public class CreateCourseDto
    {
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CoursePrice { get; set; }
        public int CategoryId { get; set; }
        public List<DateTime> ScheduleDates { get; set; } = new();
    }

    public class UpdateCourseDto
    {
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal CoursePrice { get; set; }
        public int CategoryId { get; set; }
        public List<DateTime>? ScheduleDates { get; set; }
    }

    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public DateTime ScheduleDate { get; set; }
    }

}
