
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Frontend.Models
{
    public class CourseModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Nama Course wajib diisi!.")]
        public string CourseName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Deskripsi Course wajib diisi!.")]
        [System.Text.Json.Serialization.JsonPropertyName("Price")]
        public decimal? Price { get; set; }
        [Required(ErrorMessage = "Deskripsi Course wajib diisi!.")]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Price Course wajib diisi!.")]
        [Range(1, int.MaxValue, ErrorMessage = "Price harus lebih dari 0.")]
        public decimal CoursePrice { get; set; }

        public int CategoryId { get; set; } = 1;
        public string CategoryName { get; set; } = string.Empty;
        [JsonIgnore]
        public List<ScheduleModel> Schedule { get; set; } = new();
        public List<DateTime> ScheduleDates { get; set; } = new();
        public bool IsActivated { get; set; } = true;

        [System.Text.Json.Serialization.JsonPropertyName("schedule")]
        public List<ScheduleModel>? Schedules { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

}
