using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.Features.Courses.Commands
{
    public class UpdateCourseCommand : IRequest<CourseDto?>
    {
        public int Id { get; }
        public UpdateCourseDto Dto { get; }

        public UpdateCourseCommand(int id, UpdateCourseDto dto)
        {
            Id = id;
            Dto = dto;
        }
    }

    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCourseCommandHandler> _logger;

        public UpdateCourseCommandHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<UpdateCourseCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CourseDto?> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var dto = request.Dto;

            try
            {
                var existingCourse = await _context.Courses
                    .Include(c => c.CourseSchedule)
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (existingCourse == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found for update", id);
                    return null;
                }

                //  Cek nama duplikat selain dirinya sendiri

                var existingCourseByName = await _context.Courses
                 .AsNoTracking()
                 .FirstOrDefaultAsync(c => c.CourseName.Trim().ToLower() == dto.CourseName.Trim().ToLower() && c.Id != id);

                if (existingCourseByName != null)
                {
                    _logger.LogWarning("Course with name '{CourseName}' sudah ada.", existingCourseByName.CourseName);

                    // Melempar ArgumentException untuk 400 Bad Request
                    throw new ArgumentException($"Course name '{existingCourseByName.CourseName}' sudah ada.");
                }

                var isInCart = await _context.Carts.AnyAsync(c => c.CourseId == id, cancellationToken);
                var hasMyClass = await _context.MyClasses.AnyAsync(mc => mc.CourseSchedule.CourseId == id, cancellationToken);

                bool isLocked = isInCart || hasMyClass;


                // Mapping update (manual agar tidak overwrite ID & navigasi)
                existingCourse.CourseName = dto.CourseName;
                existingCourse.Description = dto.Description;
                existingCourse.IsActivated = dto.IsActivated;
                existingCourse.CoursePrice = dto.CoursePrice;
                existingCourse.CategoryId = dto.CategoryId;
                existingCourse.UpdatedAt = DateTime.UtcNow;
                existingCourse.ImageUrl = dto.ImageUrl;

                if (dto.ScheduleDates != null)
                {
                    var existingDates = existingCourse.CourseSchedule
                        .Select(s => s.ScheduleDate.Date)
                        .OrderBy(d => d)
                        .ToList();

                    var newDates = dto.ScheduleDates
                        .Select(d => d.Date)
                        .OrderBy(d => d)
                        .ToList();

                    bool scheduleChanged = !existingDates.SequenceEqual(newDates);

                    if (scheduleChanged)
                    {
                        if (isLocked)
                        {
                            _logger.LogWarning("Course {CourseId} jadwal tidak bisa diubah karena sudah digunakan", id);
                            throw new InvalidOperationException(
                                "Course tidak dapat diubah karena masih terdapat di keranjang atau riwayat transaksi. " +
                                 "Silakan nonaktifkan course ini sebagai gantinya.");
                        }
                        
                        _logger.LogInformation("Updating schedule for course {courseId}", id);
                        
                        _context.CourseSchedules.RemoveRange(existingCourse.CourseSchedule);
       
                        foreach (var date in dto.ScheduleDates)  
                        {    
                            existingCourse.CourseSchedule.Add(new CourseSchedule
                            {
                                CourseId = existingCourse.Id,
                                ScheduleDate = date
                             });
                        }
                    }
                }

                await _context.SaveChangesAsync(cancellationToken);                
                _logger.LogInformation("Course with ID {CourseId} updated successfully. Final schedule count: {ScheduleCount}",
                    id, existingCourse.CourseSchedule.Count);

                return _mapper.Map<CourseDto>(existingCourse);
            }
            catch(ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while updating course {CourseId}", id);
                throw new InvalidOperationException($"Failed to update course due to database constraint or internal error.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error while updating course {CourseId}", id);
                throw new InvalidOperationException($"A database error occurred while trying to update course.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating course {CourseId}", id);
                throw new InvalidOperationException("An unexpected error occurred while updating the course.", ex);
            }
        }
    }
}
