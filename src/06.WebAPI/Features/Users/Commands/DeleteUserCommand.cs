using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public class DeleteUserCommand : IRequest<bool>
    {
        public int Id { get; set; }
        public DeleteUserCommand(int id)
        {
            Id = id;
        }
    }

    // Handler for the DeleteUserCommand with logger
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DeleteUserCommandHandler> _logger;
       
        public DeleteUserCommandHandler(ApplicationDbContext context, ILogger<DeleteUserCommandHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Attempting to delete User with ID: {Id}", request.Id);


                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
                if (user == null)
                {
                    _logger.LogWarning("User with ID: {Id} not found for deletion", request.Id);
                    return false;
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Successfully deleted User with ID: {Id}", request.Id);

                return true;
            }
            catch (DbUpdateException ex)
            {
                // Error saat menyimpan (misalnya jika ada masalah trigger)
                _logger.LogError(ex, "Database update error occurred while deleting user with ID {UserId}.", request.Id);
                throw new InvalidOperationException($"Failed to delete user with ID {request.Id}. Database update error.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database connection/operation error occurred while deleting user with ID {UserId}.", request.Id);
                throw new InvalidOperationException($"A database error occurred while trying to delete user with ID {request.Id}.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while deleting user with ID {UserId}.", request.Id);
                throw;
            }
        }
    }
}
