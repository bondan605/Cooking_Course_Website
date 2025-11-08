using AutoMapper;
using Humanizer;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Users.Commands
{
    public class CreateUserCommand : IRequest<UserDto>
    {
        public CreateUserDto CreateUserDto { get; }

        public CreateUserCommand(CreateUserDto createUserDto)
        {
            CreateUserDto = createUserDto;
        }
    }

    // Handle Create user with ILogger
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(ApplicationDbContext context, IMapper mapper, ILogger<CreateUserCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            var createUserDto = request.CreateUserDto;

            _logger.LogInformation("Starting CreateUserCommand for username '{Username}' and email '{Email}'.",
                createUserDto.Username, createUserDto.Email);


            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    const int DEFAULT_USER_ROLE_ID = 2;
                    int userRoleId = request.CreateUserDto.UserRoleId ?? DEFAULT_USER_ROLE_ID;

                    var userRole = await _context.UserRoles.FindAsync(new object[] { userRoleId }, cancellationToken);
                    if (userRole == null)
                    {
                        _logger.LogWarning("❌ UserRole dengan ID {UserRoleId} tidak ditemukan saat membuat user '{Username}'.",
                            userRoleId, createUserDto.Username);

                        throw new ArgumentException($"UserRole dengan ID '{userRoleId}' tidak ditemukan.");
                    }


                    if (string.IsNullOrWhiteSpace(createUserDto.Username))
                    {
                        _logger.LogWarning("Username tidak boleh kosong.");
                        throw new ArgumentException("Username tidak boleh kosong.");
                    }
                    if (string.IsNullOrWhiteSpace(createUserDto.Email))
                    {
                        _logger.LogWarning("Email tidak boleh kosong.");
                        throw new ArgumentException("Email tidak boleh kosong.");
                    }
                    if (string.IsNullOrWhiteSpace(createUserDto.Password))
                    {
                        _logger.LogWarning("Password tidak boleh kosong.");
                        throw new ArgumentException("Password tidak boleh kosong.");
                    }

                    // 🔹 Validasi unik (case-insensitive)
                    var existingUserByUsername = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Username.Trim().ToLower() == createUserDto.Username.Trim().ToLower());

                    if(existingUserByUsername != null)
                    {
                        _logger.LogWarning("Username '{Username}' sudah ada.", existingUserByUsername.Username);
                        throw new ArgumentException($"Username '{existingUserByUsername.Username}' sudah ada.");
                    }

                    var existingUserByEmail = await _context.Users
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.Email.Trim().ToLower() == createUserDto.Email.Trim().ToLower());

                    if (existingUserByEmail != null)
                    {
                        _logger.LogWarning("Email '{Email}' sudah ada.", existingUserByEmail.Email);
                        throw new ArgumentException($"Email '{existingUserByEmail.Email}' sudah ada.");
                    }

                    var user = _mapper.Map<User>(createUserDto);

                    user.Password = BCrypt.Net.BCrypt.HashPassword(createUserDto.Password, workFactor: 11);

                    user.UserRoleId = userRole.Id;
                    user.IsActivated = true;
                    user.CreatedAt = DateTime.UtcNow;

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync(cancellationToken);

                    await transaction.CommitAsync(cancellationToken);

                    _logger.LogInformation("✅ User '{Username}' created successfully (ID={Id}).", user.Username, user.Id);
                    return _mapper.Map<UserDto>(user);
                }
                catch
                {
                    _logger.LogError("❌ Error occurred while creating user '{Username}'. Rolling back transaction.", createUserDto.Username);
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
