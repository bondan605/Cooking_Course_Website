using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    public class UpdatePaymentMethodCommand : IRequest<PaymentMethodDto?>
    {
        public int Id { get; }
        public UpdatePaymentMethodDto UpdatePaymentDto { get; }

        public UpdatePaymentMethodCommand(int id, UpdatePaymentMethodDto updatePaymentDto)
        {
            Id = id;
            UpdatePaymentDto = updatePaymentDto;
        }


        // Handler for the UpdatePaymentMethodCommand
        public class UpdatePaymentMethodCommandHandler : IRequestHandler<UpdatePaymentMethodCommand, PaymentMethodDto?>
        {
            private readonly ApplicationDbContext _context;
            private readonly IMapper _mapper;
            private readonly ILogger<UpdatePaymentMethodCommandHandler> _logger;

            public UpdatePaymentMethodCommandHandler(ApplicationDbContext context, IMapper mapper, ILogger<UpdatePaymentMethodCommandHandler> logger)
            {
                _context = context;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<PaymentMethodDto?> Handle(UpdatePaymentMethodCommand request, CancellationToken cancellationTokens)
            {
                var id = request.Id;
                var updateDto = request.UpdatePaymentDto;

                try
                {                     
                    _logger.LogInformation("Updating Payment Method with ID: {Id} using data: {@UpdatePaymentDto}", id, updateDto);
                    
                    var paymentMethod = await _context.PaymentMethod
                        .FirstOrDefaultAsync(pm => pm.Id == id, cancellationTokens);
                    
                    if (paymentMethod == null)
                    {
                        _logger.LogWarning("Payment Method with ID: {Id} not found for update", id);
                        return null;
                    }

                    var existingPaymentByName = await _context.PaymentMethod
                    .AsNoTracking()
                    .FirstOrDefaultAsync(pm => pm.PaymentName.Trim().ToLower() == updateDto.PaymentName.Trim().ToLower() && pm.Id != id);

                    if (existingPaymentByName != null)
                    {
                        _logger.LogWarning("Payment Method with name '{PaymentName}' sudah ada.", existingPaymentByName.PaymentName);

                        // Melempar ArgumentException untuk 400 Bad Request
                        throw new ArgumentException($"Payment Method name '{existingPaymentByName.PaymentName}' sudah ada.");
                    }

                    // Map updated fields from DTO to entity
                    _mapper.Map(updateDto, paymentMethod);

                    _context.PaymentMethod.Update(paymentMethod);
                    await _context.SaveChangesAsync(cancellationTokens);

                    var paymentMethodDto = _mapper.Map<PaymentMethodDto>(paymentMethod);
                    _logger.LogInformation("Updated Payment Method with ID: {Id} successfully", id);

                    return paymentMethodDto;
                }
                catch (ArgumentException)
                {
                    // Melemparkan kembali ArgumentException (400 Bad Request)
                    throw;
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Database update error occurred while updating payment method with ID {PaymentMethodId}.", id);
                    throw new InvalidOperationException($"Failed to update payment method with ID {id}. Database constraint or internal error occurred.", ex);
                }
                catch (DbException ex)
                {
                    _logger.LogError(ex, "Database connection/operation error occurred while updating payment method with ID {PaymentMethodId}.", id);
                    throw new InvalidOperationException($"A database error occurred while trying to update payment method with ID {id}.", ex);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred while updating payment method with ID {PaymentMethodId}.", id);
                    throw new InvalidOperationException($"An unexpected error occurred while updating payment method with ID {id}.", ex);
                }
            }
        }
    }
}
