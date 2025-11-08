using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using Org.BouncyCastle.Crypto.Modes;

namespace MyApp.Features.Courses.Commands
{
    public class DeleteCourseCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeleteCourseCommand(int id)
        {
            Id = id;
        }
    }

    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DeleteCourseCommandHandler> _logger;

        public DeleteCourseCommandHandler(ApplicationDbContext context, ILogger<DeleteCourseCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deleting course {CourseId}", request.Id);

            var course = await _context.Courses
                .Include(c => c.CourseSchedule)
                .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

            if (course == null)
            {
                _logger.LogWarning("Course {CourseId} not found for deletion", request.Id);
                throw new KeyNotFoundException($"Course with ID {request.Id} not found.");
            }

            var isInCart = await _context.Carts.AnyAsync(c => c.CourseId == request.Id, cancellationToken);
            var hasMyClass = await _context.MyClasses
                .AnyAsync(mc => mc.CourseSchedule.CourseId == request.Id, cancellationToken);

            if (isInCart || hasMyClass)
            {
                _logger.LogWarning("Cannot delete course {CourseId} - still referenced in Cart or Transactions", request.Id);
                throw new InvalidOperationException(
                    "Course tidak dapat dihapus karena masih terdapat di keranjang atau riwayat transaksi. " +
                    "Silakan nonaktifkan course ini sebagai gantinya."
                );
            }

            // hapus courses schedule
            if (course.CourseSchedule != null && course.CourseSchedule.Count > 0)
            {
                _context.CourseSchedules.RemoveRange(course.CourseSchedule);
                _logger.LogInformation("Deleted {Count} schedules for course {CourseId}",
                    course.CourseSchedule.Count, request.Id);
            }
            
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Course {CourseId} deleted successfully", request.Id);
            return true;
        }
    }
}
