using System.ComponentModel.DataAnnotations;
namespace Frontend.Models
{
    public class CategoryModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CourseCount { get; set; }
        public bool IsActivated { get; set; }
    }

    // 👇 dipakai saat Add/Edit agar sesuai dengan Create/UpdateCategoryDto
    public class CategoryCreateUpdateModel
    {
        [Required(ErrorMessage = "Category name wajib diisi")]
        public string CategoryName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Description wajib diisi")]
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; } = true;
    }
}
