using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;

namespace MyApp.WebAPI.Services
{
    public class MyClassService : IMyClassService
    {
        private readonly ApplicationDbContext _context;

        public MyClassService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MyClassDto>> GetMyClassesAsync(int userId)
        {
            var myClasses = await _context.MyClasses
                .Where(mc => mc.UserId == userId)
                .Include(mc => mc.Course)
                    .ThenInclude(c => c.Category)
                .Include(mc => mc.CourseSchedule)
                .Select(mc => new MyClassDto
                {
                    CourseName = mc.Course.CourseName,
                    CategoryName = mc.Course.Category.CategoryName,
                    ScheduleDate = mc.CourseSchedule.ScheduleDate,
                    ImageUrl = mc.Course.ImageUrl
                })
                .ToListAsync();

            return myClasses;
        }
    }
}
