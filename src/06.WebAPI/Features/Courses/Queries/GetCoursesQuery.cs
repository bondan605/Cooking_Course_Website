using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.Features.Courses.Queries
{
    // Query class (request object)
    public class GetCoursesQuery : IRequest<PagedResponse<IEnumerable<CourseDto>>>
    {
        public CourseQueryParameters Parameters { get; }

        public GetCoursesQuery(CourseQueryParameters parameters)
        {
            Parameters = parameters;
        }
    }

    // Handler class (query logic)
    public class GetCoursesQueryHandler : IRequestHandler<GetCoursesQuery, PagedResponse<IEnumerable<CourseDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCoursesQueryHandler> _logger;

        public GetCoursesQueryHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<GetCoursesQueryHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<CourseDto>>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
        {
            var parameters = request.Parameters;

            try
            {
                _logger.LogInformation("Fetching courses with parameters: {@Parameters}", parameters);

                var query = _context.Courses
                    .Include(p => p.Category)
                    .Include(p => p.CourseSchedule)
                    .AsQueryable();

                // 🔍 Filtering
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(p =>
                        p.CourseName.Contains(parameters.Search) ||
                        p.Description.Contains(parameters.Search));
                }

                if (parameters.CategoryId.HasValue)
                    query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);

                if (parameters.MinPrice.HasValue)
                    query = query.Where(p => p.CoursePrice >= parameters.MinPrice.Value);

                if (parameters.MaxPrice.HasValue)
                    query = query.Where(p => p.CoursePrice <= parameters.MaxPrice.Value);

                // 🔽 Sorting
                query = parameters.SortBy.ToLower() switch
                {
                    "price" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CoursePrice)
                        : query.OrderBy(p => p.CoursePrice),

                    "createdat" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CreatedAt)
                        : query.OrderBy(p => p.CreatedAt),

                    "name" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CourseName)
                        : query.OrderBy(p => p.CourseName),

                    _ => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.Id)
                        : query.OrderBy(p => p.Id)
                };

                // 📊 Pagination
                var totalRecords = await query.CountAsync(cancellationToken);
                var courses = await query
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync(cancellationToken);

                // 🔄 Mapping
                var courseDtos = _mapper.Map<IEnumerable<CourseDto>>(courses);

                // 📦 Paged Response
                var response = PagedResponse<IEnumerable<CourseDto>>.Create(
                    courseDtos,
                    parameters.PageNumber,
                    parameters.PageSize,
                    totalRecords);

                _logger.LogInformation("Fetched {Count} courses successfully", response.Data.Count());
                return response;
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error occurred while fetching courses.");
                throw new InvalidOperationException("Failed to retrieve course list due to a database operation error.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in GetCoursesQueryHandler.");
                throw new InvalidOperationException("Failed to retrieve course list", ex);
            }
        }
    }
}
