using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using System.Data.Common;
using System.Threading;

namespace MyApp.WebAPI.Features.Users.Queries
{
    public class GetUsersByIdQuery : IRequest<UserDto>
    {
        public int Id { get; }
        public GetUsersByIdQuery(int id)
        {
            Id = id;
        }

        // Handler for the GetUsersByIdQuery with ILogger
        public class GetUsersByIdQueryHandler : IRequestHandler<GetUsersByIdQuery, UserDto>
        {
            private readonly ApplicationDbContext _context;
            private readonly IMapper _mapper;
            private readonly ILogger<GetUsersByIdQueryHandler> _logger;

            public GetUsersByIdQueryHandler(ApplicationDbContext context, IMapper mapper, ILogger<GetUsersByIdQueryHandler> logger)
            {
                _context = context;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<UserDto> Handle(GetUsersByIdQuery request, CancellationToken cancellationTokens)
            {
                try
                {
                    _logger.LogInformation("Fetching User with ID: {Id}", request.Id);

                    var user = await _context.Users
                       .Include(u => u.UserRole)
                       .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationTokens);

                    if (user == null)
                    {
                        _logger.LogWarning("User with ID: {Id} not found", request.Id);
                        return null;
                    }

                    var userDto = _mapper.Map<UserDto>(user);
                    _logger.LogInformation("Fetched User with ID: {Id} successfully", request.Id);

                    return userDto;
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Request to fetch user with ID {Id} was canceled.", request.Id);
                    throw;
                }
                catch (DbException dbEx)
                {
                    _logger.LogError(dbEx, "Database error occurred while fetching User with ID: {Id}", request.Id);
                    throw new InvalidOperationException($"Failed to retrieve user with ID {request.Id} due to a database operation error.", dbEx);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while fetching User with ID: {Id}", request.Id);
                    throw new InvalidOperationException($"Error while fetching User while retrieving user with ID {request.Id}.", ex);
                }
            }
        }

    }
}
