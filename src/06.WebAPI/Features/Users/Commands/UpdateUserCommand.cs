using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public class UpdateUserCommand : IRequest<UserDto>
    {
        public int Id { get; }
        public UpdateUserDto UpdateUserDto { get; }
        public UpdateUserCommand(int id, UpdateUserDto updateUserDto)
        {
            Id = id;
            UpdateUserDto = updateUserDto;
        }
    }

    // Handler for UpdateUserCommand with ILogger
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateUserCommandHandler> _logger;

        public UpdateUserCommandHandler(ApplicationDbContext context, IMapper mapper, ILogger<UpdateUserCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            var id = request.Id;
            var updateUserDto = request.UpdateUserDto;

            _logger.LogInformation("Starting UpdateUserCommand for user ID {Id} with new username '{Username}' and email '{Email}'.",
        id, updateUserDto.Username, updateUserDto.Email);

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var existingUser = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
                    if (existingUser == null)
                    {
                        _logger.LogWarning("User with ID {Id} not found.", id);
                        throw new KeyNotFoundException($"User dengan ID '{id}' tidak ditemukan.");
                    }

                    _logger.LogDebug("User found: {Username} ({Email}), role ID={RoleId}", existingUser.Username, existingUser.Email, existingUser.UserRoleId);

                    // 🔹 Validasi unik (case-insensitive)

                    var existingUserByUsername = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Username.Trim().ToLower() == updateUserDto.Username.Trim().ToLower() && u.Id != id);

                    if (existingUserByUsername != null)
                    {
                        _logger.LogWarning("Username '{Username}' sudah ada.", existingUserByUsername.Username);
                        throw new ArgumentException($"Username '{existingUserByUsername.Username}' sudah ada.");
                    }

                    var existingUserByEmail = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Email.Trim().ToLower() == updateUserDto.Email.Trim().ToLower() && u.Id != id);

                    if (existingUserByEmail != null)
                    {
                        _logger.LogWarning("Email '{Email}' sudah ada.", existingUserByEmail.Email);
                        throw new ArgumentException($"Email '{existingUserByEmail.Email}' sudah ada.");
                    }


                    // 🔹 Update field
                    existingUser.Username = updateUserDto.Username ?? existingUser.Username;
                    existingUser.Email = updateUserDto.Email ?? existingUser.Email;
                    existingUser.IsActivated = updateUserDto.IsActivated;
                    existingUser.UserRoleId = updateUserDto.UserRoleId ?? existingUser.UserRoleId;
                    existingUser.UpdatedAt = DateTime.UtcNow;

                    if (!string.IsNullOrWhiteSpace(updateUserDto.Password))
                    {
                        _logger.LogInformation("Password for user ID {Id} is being updated.", id);
                        //existingUser.Password = updateUserDto.Password;
                        existingUser.Password = BCrypt.Net.BCrypt.HashPassword(updateUserDto.Password, workFactor: 11);
                    }

                    _context.Users.Update(existingUser);
                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("✅ User '{Username}' updated successfully (ID={Id}).", existingUser.Username, existingUser.Id);
                    return _mapper.Map<UserDto>(existingUser);
                }
                catch
                {
                    _logger.LogError("❌ Error occurred while creating user '{Username}'. Rolling back transaction.", updateUserDto.Username);
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
