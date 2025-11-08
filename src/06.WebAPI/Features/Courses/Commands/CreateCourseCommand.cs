using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.Features.Courses.Commands
{
    // Command untuk membuat course baru
    public class CreateCourseCommand : IRequest<CourseDto>
    {
        public CreateCourseDto CreateCourseDto { get; }

        public CreateCourseCommand(CreateCourseDto createCourseDto)
        {
            CreateCourseDto = createCourseDto;
        }
    }

    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCourseCommandHandler> _logger;

        public CreateCourseCommandHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<CreateCourseCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var dto = request.CreateCourseDto;

            try
            {
                var existingCourseByName = await _context.Courses
                 .AsNoTracking()
                 .FirstOrDefaultAsync(c => c.CourseName.Trim().ToLower() == dto.CourseName.Trim().ToLower());

                if (existingCourseByName != null)
                {
                    _logger.LogWarning("Course with name '{CourseName}' sudah ada.", existingCourseByName.CourseName);

                    // Melempar ArgumentException untuk 400 Bad Request
                    throw new ArgumentException($"Course name '{existingCourseByName.CourseName}' sudah ada.");
                }

                // 🔍 Validasi kategori
                var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == dto.CategoryId, cancellationToken);
                if (!categoryExists)
                {
                    _logger.LogWarning("Category with ID {CategoryId} does not exist", dto.CategoryId);
                    throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist");
                }

                // 🧩 Mapping CreateCourseDto → Course entity
                var course = _mapper.Map<Course>(dto);

                // 🗓️ Tambahkan jadwal jika ada
                if (dto.ScheduleDates != null && dto.ScheduleDates.Any())
                {
                    course.CourseSchedule = dto.ScheduleDates
                        .Select(date => new CourseSchedule
                        {
                            ScheduleDate = date
                        })
                        .ToList();
                }

                // 💾 Simpan ke database
                _context.Courses.Add(course);
                await _context.SaveChangesAsync(cancellationToken);

                // 🔄 Reload relasi untuk mapping DTO yang lengkap
                await _context.Entry(course).Reference(p => p.Category).LoadAsync(cancellationToken);
                await _context.Entry(course).Collection(p => p.CourseSchedule).LoadAsync(cancellationToken);

                _logger.LogInformation("Course created successfully: {CourseName} (ID: {CourseId})", course.CourseName, course.Id);

                // 🔁 Kembalikan DTO
                return _mapper.Map<CourseDto>(course);
            }
            catch (ArgumentException)
            {
                throw; // biar langsung dilempar ke controller (BadRequest)
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while creating course {CourseName}", dto.CourseName);
                throw new InvalidOperationException($"Failed to create course. Database constraint or internal error occurred.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error while creating course {CourseName}", dto.CourseName);
                throw new InvalidOperationException($"A database error occurred while trying to create course.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating course {CourseName}", dto.CourseName);
                throw new InvalidOperationException("An unexpected error occurred while creating the course.", ex);
            }
        }
    }
}
