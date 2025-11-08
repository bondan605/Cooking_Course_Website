using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using System.Data.Common;

namespace MyApp.WebAPI.Features.PaymentMethods.Queries
{
        public class GetPaymentMethodByIdQuery : IRequest<PaymentMethodDto?>
        {
            public int Id { get; }
            public GetPaymentMethodByIdQuery(int id)
            {
                Id = id;
            }
        }

        // Handler for the GetPaymentMethodByIdQuery with Ilogger
        public class GetPaymentMethodByIdQueryHandler : IRequestHandler<GetPaymentMethodByIdQuery, PaymentMethodDto?>
        {
            private readonly ApplicationDbContext _context;
            private readonly IMapper _mapper;
            private readonly ILogger<GetPaymentMethodByIdQueryHandler> _logger;
            public GetPaymentMethodByIdQueryHandler(ApplicationDbContext context, IMapper mapper, ILogger<GetPaymentMethodByIdQueryHandler> logger)
            {
                _context = context;
                _mapper = mapper;
                _logger = logger;
            }
            public async Task<PaymentMethodDto?> Handle(GetPaymentMethodByIdQuery request, CancellationToken cancellationTokens)
            {
                try
                {
                    _logger.LogInformation("Fetching Payment Method with ID: {Id}", request.Id);

                    var paymentMethod = await _context.PaymentMethod
                        .FirstOrDefaultAsync(pm => pm.Id == request.Id, cancellationTokens);

                    if (paymentMethod == null)
                    {
                        _logger.LogWarning("Payment Method with ID: {Id} not found", request.Id);
                        return null;
                    }

                    var paymentMethodDto = _mapper.Map<PaymentMethodDto>(paymentMethod);

                    _logger.LogInformation("Fetched Payment Method with ID: {Id} fetched successfully", request.Id);
                    return paymentMethodDto;
                }
                catch (DbException dbEx)
                {
                    _logger.LogError(dbEx, "Database error occurred while fetching Payment Method with ID: {Id}", request.Id);
                    throw new InvalidOperationException($"Failed to retrieve Payment Method with ID {request.Id} due to a database operation error.", dbEx);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while fetching Payment Method with ID: {Id}", request.Id);
                    throw new InvalidOperationException($"Unexpected error occurred while retrieving course with ID {request.Id}.", ex);
                }
            }
        }
}
