using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;

namespace MyApp.Features.MyClasses.Queries
{
    public class GetMyClassesQuery : IRequest<List<MyClassDto>>
    {
        public int UserId { get; }

        public GetMyClassesQuery(int userId)
        {
            UserId = userId;
        }
    }

    public class GetMyClassesQueryHandler : IRequestHandler<GetMyClassesQuery, List<MyClassDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<GetMyClassesQueryHandler> _logger;

        public GetMyClassesQueryHandler(ApplicationDbContext context, ILogger<GetMyClassesQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<MyClassDto>> Handle(GetMyClassesQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Fetching MyClasses for User ID: {UserId}", request.UserId);

            var myClasses = await _context.MyClasses
                .Where(mc => mc.UserId == request.UserId)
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
                .ToListAsync(cancellationToken);

            if (myClasses.Count == 0)
            {
                _logger.LogWarning("No MyClasses found for User ID: {UserId}", request.UserId);
            }
            else
            {
                _logger.LogInformation("Retrieved {Count} MyClasses for User ID: {UserId}", myClasses.Count, request.UserId);
            }

            return myClasses;
        }
    }
}
