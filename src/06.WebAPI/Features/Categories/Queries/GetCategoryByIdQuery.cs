using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Categories.Queries
{
    // ✅ Query: Ambil 1 kategori berdasarkan ID
    public class GetCategoryByIdQuery : IRequest<CategoryDto?>
    {
        public int Id { get; }

        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }

    // ✅ Handler: Menangani eksekusi query
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GetCategoryByIdQueryHandler> _logger;

        public GetCategoryByIdQueryHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<GetCategoryByIdQueryHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Fetching category with ID {CategoryId}", request.Id);

                var category = await _context.Categories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CategoryId == request.Id, cancellationToken);

                if (category == null)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found", request.Id);
                    return null;
                }

                var categoryDto = _mapper.Map<CategoryDto>(category);

                _logger.LogInformation("Fetched category with ID {CategoryId} successfully", request.Id);
                return categoryDto;
            }
            catch (DbException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while fetching category with ID {Id}", request.Id);
                throw new InvalidOperationException($"Failed to retrieve category with ID {request.Id} due to a database operation error.", dbEx);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "EF Core operation error occurred while fetching category with ID {Id}", request.Id);
                throw new InvalidOperationException($"Failed to retrieve category with ID {request.Id} due to an internal operation error.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while fetching category with ID {Id}", request.Id);
                throw new InvalidOperationException($"Unexpected error occurred while retrieving category with ID {request.Id}.", ex);
            }
        }
    }
}
