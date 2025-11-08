using AutoMapper;
using Humanizer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.PaymentMethods.Commands
{
    // Command for creating a new Payment Method
    public class CreatePaymentMethodCommand : IRequest<PaymentMethodDto>
    {

        public CreatePaymentMethodDto CreatePaymentDto { get; }

        public CreatePaymentMethodCommand(CreatePaymentMethodDto createPaymentDto)
        {
            CreatePaymentDto = createPaymentDto;
        }
    }

    public class CreatePaymentMethodCommandHandler : IRequestHandler<CreatePaymentMethodCommand, PaymentMethodDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePaymentMethodCommandHandler> _logger;

        public CreatePaymentMethodCommandHandler(ApplicationDbContext context, IMapper mapper, ILogger<CreatePaymentMethodCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PaymentMethodDto> Handle(CreatePaymentMethodCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Creating a new Payment Method with data: {@CreatePaymentDto}", request.CreatePaymentDto);

                // Tambahkan validasi unik (jika ada, misalnya PaymentName harus unik)
                var existingPaymentByName = await _context.PaymentMethod
                    .AsNoTracking()
                    .FirstOrDefaultAsync(pm => pm.PaymentName.Trim().ToLower() == request.CreatePaymentDto.PaymentName.Trim().ToLower());

                if (existingPaymentByName != null)
                {
                    _logger.LogWarning("Payment Method with name '{PaymentName}' sudah ada.", existingPaymentByName.PaymentName);

                    // Melempar ArgumentException untuk 400 Bad Request
                    throw new ArgumentException($"Payment Method '{existingPaymentByName.PaymentName}' sudah ada.");
                }
        
                var paymentMethod = _mapper.Map<PaymentMethod>(request.CreatePaymentDto);

                _context.PaymentMethod.Add(paymentMethod);

                await _context.SaveChangesAsync(cancellationToken);

                var paymentMethodDto = _mapper.Map<PaymentMethodDto>(paymentMethod);

                _logger.LogInformation("Created Payment Method with ID: {Id} successfully", paymentMethod.Id);

                return paymentMethodDto;
            }
            catch (ArgumentException)
            {
                throw; // biar langsung dilempar ke controller (BadRequest)
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error while creating Payment Method {PaymentName}", request.CreatePaymentDto.PaymentName);
                throw new InvalidOperationException($"Failed to create Payment Method. Database constraint or internal error occurred.", ex);
            }
            catch (DbException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while creating a new Payment Method");
                throw new InvalidOperationException("Failed to create Payment Method due to a database operation error.", dbEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new Payment Method");
                throw new InvalidOperationException("Unexpected error occurred while creating a new Payment Method.", ex);
            }
        }
    }
}
