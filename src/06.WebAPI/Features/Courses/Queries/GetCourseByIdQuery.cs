using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using System.Data.Common;

namespace MyApp.Features.Courses.Queries
{
    // Query untuk mendapatkan course berdasarkan ID
    public class GetCourseByIdQuery : IRequest<CourseDto?>
    {
        public int Id { get; }

        public GetCourseByIdQuery(int id)
        {
            Id = id;
        }
    }

    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCourseByIdQueryHandler> _logger;

        public GetCourseByIdQueryHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<GetCourseByIdQueryHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching course with ID {CourseId}", request.Id);

                var course = await _context.Courses
                    .Include(p => p.Category)
                    .Include(p => p.CourseSchedule)
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                if (course == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found", request.Id);
                    return null;
                }

                var dto = _mapper.Map<CourseDto>(course);

                _logger.LogInformation("Course with ID {CourseId} fetched successfully", request.Id);
                return dto;
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error occurred while fetching course with ID {CourseId}.", request.Id);
                throw new InvalidOperationException($"Failed to retrieve course with ID {request.Id} due to a database operation error.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while fetching course with ID {CourseId}.", request.Id);
                throw new InvalidOperationException($"Unexpected error occurred while retrieving course with ID {request.Id}.", ex);
            }
        }
    }
}
