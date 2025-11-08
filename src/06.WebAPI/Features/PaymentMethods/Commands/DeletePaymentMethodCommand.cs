using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using System.Data.Common;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    public class DeletePaymentMethodCommand : IRequest<bool>
    {
        public int Id { get; set; }

        public DeletePaymentMethodCommand(int id)
        {
            Id = id;
        }

        // Handler for the DeletePaymentMethodCommand with logger
        public class DeletePaymentMethodCommandHandler : IRequestHandler<DeletePaymentMethodCommand, bool>
        {
            private readonly ApplicationDbContext _context;
            private readonly ILogger<DeletePaymentMethodCommandHandler> _logger;
            public DeletePaymentMethodCommandHandler(ApplicationDbContext context, ILogger<DeletePaymentMethodCommandHandler> logger)
            {
                _context = context;
                _logger = logger;
            }
            public async Task<bool> Handle(DeletePaymentMethodCommand request, CancellationToken cancellationToken)
            {
                try
                {
                    _logger.LogInformation("Attempting to delete Payment Method with ID: {Id}", request.Id);

                    var paymentMethod = await _context.PaymentMethod
                        .FirstOrDefaultAsync(pm => pm.Id == request.Id, cancellationToken);

                    if (paymentMethod == null)
                    {
                        _logger.LogWarning("Payment Method with ID: {Id} not found for deletion", request.Id);
                        return false;
                    }

                    _context.PaymentMethod.Remove(paymentMethod);
                    await _context.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Successfully deleted Payment Method with ID: {Id}", request.Id);

                    return true;
                }
                catch (DbUpdateException ex)
                {
                    // Error saat menyimpan (misalnya jika IsActivated tidak ada atau ada masalah trigger)
                    _logger.LogError(ex, "Database update error occurred while soft deleting payment method with ID {PaymentMethodId}.", request.Id);
                    throw new InvalidOperationException($"Failed to soft delete payment method with ID {request.Id}. Database update error.", ex);
                }
                catch (DbException ex)
                {
                    _logger.LogError(ex, "Database connection/operation error occurred while soft deleting payment method with ID {PaymentMethodId}.", request.Id);
                    throw new InvalidOperationException($"A database error occurred while trying to soft delete payment method with ID {request.Id}.", ex);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while deleting Payment Method with ID: {Id}", request.Id);
                    throw new InvalidOperationException($"Failed to delete Payment Method with ID {request.Id}.", ex);
                }
            }
        }

    }
}
