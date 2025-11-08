using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Users.Queries
{
    public class GetUsersQuery : IRequest<PagedResponse<IEnumerable<UserDto>>>
    {
        public UserQueryParameters Parameters { get; }
        public GetUsersQuery(UserQueryParameters parameters)
        {
            Parameters = parameters;
        }
    }

    // Handler for the GetUsersQuery with ILogger
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PagedResponse<IEnumerable<UserDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUsersQueryHandler> _logger;

        public GetUsersQueryHandler(ApplicationDbContext context, IMapper mapper, ILogger<GetUsersQueryHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<UserDto>>> Handle(GetUsersQuery request, CancellationToken cancellationTokens)
        {
            var parameters = request.Parameters;
            try
            {
                _logger.LogInformation("Fetching Users with parameters: {@Parameters}", parameters);

                var query = _context.Users.AsQueryable();
                
                // Filtering
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    string searchLower = parameters.Search.ToLower();

                    _logger.LogInformation("Applying search filter for: {SearchTerm}", searchLower);

                    query = query.Where(u => u.Username.ToLower().Contains(searchLower) ||
                                            u.Email.ToLower().Contains(searchLower));
                }

                // Sorting

                query = parameters.SortBy?.ToLower() switch
                {
                    "email" => parameters.SortDirection == "desc" ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),
                    "name" => parameters.SortDirection == "desc" ? query.OrderByDescending(u => u.Username) : query.OrderBy(u => u.Username),

                    "createdat" => parameters.SortDirection == "desc" ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
                    
                    _ => parameters.SortDirection.ToLower() == "desc"
                           ? query.OrderByDescending(u => u.Id)
                           : query.OrderBy(u => u.Id)
                };

                _logger.LogInformation("Sorting applied by '{SortBy}' in '{SortDirection}' order.",
                        parameters.SortBy ?? "username", parameters.SortDirection ?? "asc");

                // Pagination
                var totalItems = await query.CountAsync(cancellationTokens);
                // Terapkan pagination menggunakan Skip dan Take
                var users = await query
                    .Include(u => u.UserRole)
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync(cancellationTokens);

                if (!users.Any())
                {
                    _logger.LogWarning("No users found for the given parameters: {@Parameters}", parameters);
                }

                // Mapping entity User ke UserDto
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
                _logger.LogInformation("Fetched {Count} users for page {PageNumber} of size {PageSize}.", userDtos.Count(), parameters.PageNumber, parameters.PageSize);

                return PagedResponse<IEnumerable<UserDto>>.Create(userDtos, parameters.PageNumber, parameters.PageSize, totalItems);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error occurred while fetching users.");
                throw new InvalidOperationException("Failed to retrieve user list due to a database operation error.", ex); ;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching User in GetUsersAsync.");
                throw new InvalidOperationException("Failed to retrieve user list due to a database operation error.", ex);
            }
        }
    }
}
