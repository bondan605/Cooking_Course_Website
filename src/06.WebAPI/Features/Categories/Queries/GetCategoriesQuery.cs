using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Categories.Queries
{
    // Query untuk mendapatkan semua kategori (dengan pagination & search)
    public class GetCategoriesQuery : IRequest<PagedResponse<IEnumerable<CategoryDto>>>
    {
        public CategoryQueryParameters Parameters { get; }

        public GetCategoriesQuery(CategoryQueryParameters parameters)
        {
            Parameters = parameters;
        }
    }

    // Handler
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, PagedResponse<IEnumerable<CategoryDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCategoriesQueryHandler> _logger;

        public GetCategoriesQueryHandler(ApplicationDbContext context, IMapper mapper, ILogger<GetCategoriesQueryHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<CategoryDto>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching categories with pagination");

                var parameters = request.Parameters;
                var query = _context.Categories.AsQueryable();

                // 🔍 Search filter
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(c =>
                        c.CategoryName.Contains(parameters.Search) ||
                        c.Description.Contains(parameters.Search));
                }

                // ↕️ Sorting
                query = parameters.SortBy?.ToLower() switch
                {
                    "createdat" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(c => c.CreatedAt)
                        : query.OrderBy(c => c.CreatedAt),
                    _ => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(c => c.CategoryId)
                        : query.OrderBy(c => c.CategoryId)
                };

                // 📄 Pagination
                var totalRecords = await query.CountAsync(cancellationToken);
                var categories = await query
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync(cancellationToken);

                var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

                _logger.LogInformation("Fetched {Count} categories successfully", categoryDtos.Count());

                // ✅ Return dalam format PagedResponse
                return PagedResponse<IEnumerable<CategoryDto>>.Create(
                    categoryDtos,
                    parameters.PageNumber,
                    parameters.PageSize,
                    totalRecords);
            }
                catch (DbException ex)
                {
                    // Menangkap error koneksi atau query level database

                    _logger.LogError(ex, "Database error occurred while fetching categories.");
                    throw new InvalidOperationException("Failed to retrieve categories due to a database operation error.", ex);
                }
                catch (InvalidOperationException ex)
                {
                    // Menangkap InvalidOperationException yang sering dibungkus oleh EF Core

                    _logger.LogError(ex, "EF Core operation error occurred while fetching categories.");
                    throw new InvalidOperationException("Failed to retrieve categories due to an internal operation error.", ex);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred in GetCategoriesAsync.");
                    throw new InvalidOperationException("An error occurred while retrieving categories.", ex);
                }
        }
    }
}
