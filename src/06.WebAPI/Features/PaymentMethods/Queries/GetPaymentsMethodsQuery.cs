using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.PaymentMethods.Queries
{
    public class GetPaymentMethodsQuery : IRequest<PagedResponse<IEnumerable<PaymentMethodDto>>>
    {
        public PaymentMethodQueryParameters Parameters { get; }
        public GetPaymentMethodsQuery(PaymentMethodQueryParameters parameters)
        {
            Parameters = parameters;
        }

        // Handler for the GetPaymentsMethodsQuery with Ilogger
        public class GetPaymentMethodsQueryHandler : IRequestHandler<GetPaymentMethodsQuery, PagedResponse<IEnumerable<PaymentMethodDto>>>
        { 
            private readonly ApplicationDbContext _context;
            private readonly IMapper _mapper;
            private readonly ILogger<GetPaymentMethodsQueryHandler> _logger;

            public GetPaymentMethodsQueryHandler(ApplicationDbContext context, IMapper mapper, ILogger<GetPaymentMethodsQueryHandler> logger)
            {
                _context = context;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<PagedResponse<IEnumerable<PaymentMethodDto>>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationTokens)
            {
                var parameters = request.Parameters;

                try
                {
                    _logger.LogInformation("Fetching Payment Methods with parameters: {@Parameters}", parameters);

                    var query = _context.PaymentMethod.AsQueryable();

                    // Filtering
                    if (!string.IsNullOrEmpty(parameters.Search))
                    {
                        string searchLower = parameters.Search.ToLower();
                        _logger.LogInformation("Applying search filter for: {SearchLower}", searchLower);

                        query = query.Where(pm => pm.PaymentName.ToLower().Contains(searchLower));
                    }

                    if (parameters.IsActivated.HasValue)
                    {
                        query = query.Where(pm => pm.IsActivated == parameters.IsActivated.Value);
                    }

                    
                    // Sorting

                    query = parameters.SortBy?.ToLower() switch
                    {
                        "name" => parameters.SortDirection.ToLower() == "desc"
                            ? query.OrderByDescending(p => p.PaymentName)   // Descending: Z to A
                            : query.OrderBy(p => p.PaymentName),

                        "isactivated" => parameters.SortDirection == "desc" ? query.OrderByDescending(pm => pm.IsActivated) : query.OrderBy(pm => pm.IsActivated),

                        _ => parameters.SortDirection.ToLower() == "desc"
                            ? query.OrderByDescending(p => p.Id)
                            : query.OrderBy(p => p.Id)
                    };

                    // Pagination
                    var totalItems = await query.CountAsync(cancellationTokens);

                    // Terapkan pagination menggunakan Skip dan Take
                    var paymentMethods = await query
                        .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                        .Take(parameters.PageSize)
                        .ToListAsync(cancellationTokens);

                    if (!paymentMethods.Any())
                    {
                        _logger.LogWarning("No Payment Methods found for the given parameters: {@Parameters}", parameters);
                    }

                    // Mapping entity  ke PaymentMethodDto
                    var paymentDtos = _mapper.Map<IEnumerable<PaymentMethodDto>>(paymentMethods);

                    // Membuat PagedResponse
                    var response = PagedResponse<IEnumerable<PaymentMethodDto>>.Create(
                        paymentDtos,                    
                        parameters.PageNumber,          
                        parameters.PageSize,            
                        totalItems);

                    _logger.LogInformation("Fetched {Count} payment methods (page {PageNumber} / size {PageSize}).",
                        paymentDtos.Count(), parameters.PageNumber, parameters.PageSize);

                    return response;
                }
                catch (DbException ex)
                {
                    // Menangkap error koneksi atau query level database

                    _logger.LogError(ex, "Database error occurred while fetching payment methods.");
                    throw new InvalidOperationException("Failed to retrieve payment methods due to a database operation error.", ex);
                }
                catch (InvalidOperationException ex)
                {
                    // Menangkap InvalidOperationException yang sering dibungkus oleh EF Core

                    _logger.LogError(ex, "EF Core operation error occurred while fetching payment methods.");
                    throw new InvalidOperationException("Failed to retrieve payment methods due to an internal operation error.", ex);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An unexpected error occurred in GetPaymentMethodsAsync.");
                    throw new InvalidOperationException("An error occurred while retrieving payment method.", ex);
                }
            }
        }

        

    }
}
