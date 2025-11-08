using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    // Command untuk menghapus kategori berdasarkan ID
    public class DeleteCategoryCommand : IRequest<bool>
    {
        public int Id { get; }

        public DeleteCategoryCommand(int id)
        {
            Id = id;
        }
    }

    // Handler untuk DeleteCategoryCommand
    public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DeleteCategoryCommandHandler> _logger;

        public DeleteCategoryCommandHandler(
            ApplicationDbContext context,
            ILogger<DeleteCategoryCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Attempting to delete category with ID {CategoryId}", request.Id);

                var category = await _context.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == request.Id, cancellationToken);

                if (category == null)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found for deletion", request.Id);
                    return false;
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Category with ID {CategoryId} deleted successfully", request.Id);
                return true;
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "EF Core update error while deleting category with ID {CategoryId}", request.Id);
                throw new InvalidOperationException($"Failed to delete category with ID {request.Id} due to database update issues.", dbEx);
            }
            catch (DbException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while deleting category with ID {CategoryId}", request.Id);
                throw new InvalidOperationException($"Database error occurred while deleting category with ID {request.Id}.", dbEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while deleting category with ID {CategoryId}", request.Id);
                throw new InvalidOperationException($"Unexpected error occurred while deleting category with ID {request.Id}.", ex);
            }
        }
    }
}
