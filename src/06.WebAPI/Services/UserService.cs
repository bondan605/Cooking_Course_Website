using AutoMapper;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace MyApp.WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;

        public UserService(ApplicationDbContext context, IMapper mapper, ILogger<UserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PagedResponse<IEnumerable<UserDto>>> GetUsersAsync(UserQueryParameters parameters)
        {
            try
            {
                var query = _context.Users.AsQueryable();
                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    string searchLower = parameters.Search.ToLower();

                    query = query.Where(u => u.Username.ToLower().Contains(searchLower) ||
                                            u.Email.ToLower().Contains(searchLower));
                }

                // ========== APPLY SORTING ==========
                // Switch expression untuk determine sorting logic berdasarkan SortBy parameter
                query = parameters.SortBy?.ToLower() switch
                {
                    "email" => parameters.SortDirection == "desc" ? query.OrderByDescending(u => u.Email) : query.OrderBy(u => u.Email),

                    "createdat" => parameters.SortDirection == "desc" ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
                    _ => query.OrderBy(u => u.Username), // Default sorting
                };


                // ========== PAGINATION ==========
                // Hitung total items sebelum pagination diterapkan
                var totalItems = await query.CountAsync();
                // Terapkan pagination menggunakan Skip dan Take
                var users = await query
                    .Include(u => u.UserRole)
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                    .Take(parameters.PageSize)
                    .ToListAsync();
                // Mapping entity User ke UserDto
                var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);


                // Return hasil dalam bentuk PagedResponse
                return PagedResponse<IEnumerable<UserDto>>.Create(
                    userDtos,                    // Data yang akan dikembalikan
                    parameters.PageNumber,          // Current page number
                    parameters.PageSize,            // Page size
                    totalItems);

            }
            catch (DbException ex)
            {
                // Error database (koneksi, timeout, dsb.)
                _logger.LogError(ex, "Database error occurred while fetching users.");
                // Ubah menjadi InvalidOperationException agar ditangkap oleh Middleware (default: 500)
                throw new InvalidOperationException("Failed to retrieve user list due to a database operation error.", ex);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error while fetching User in GetUsersAsync.");
                throw new InvalidOperationException("Failed to retrieve user list due to a database operation error.", ex);
            }
            
        }

        // Get user by ID
        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _context.Users
                       .Include(u => u.UserRole)
                       .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                {
                    _logger.LogWarning("User dengan ID {UserId} tidak ditemukan.", id);
                    return null;
                }
                return user != null ? _mapper.Map<UserDto>(user) : null;
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error occurred while fetching user with ID {UserId}.", id);
                throw new InvalidOperationException($"Failed to retrieve user with ID {id} due to a database operation error.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in GetUserByIdAsync for ID {UserId}.", id);
                throw new InvalidOperationException($"Error while fetching User while retrieving user with ID {id}.", ex);
            }
            
        }


        // Create new user
        public async Task<UserDto> CreateUserAsync(CreateUserDto createUserDto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    const int DEFAULT_USER_ROLE_ID = 2;
                    int userRoleId = createUserDto.UserRoleId ?? DEFAULT_USER_ROLE_ID;

                    var userRole = await _context.UserRoles.FindAsync(userRoleId)
                        ?? throw new ArgumentException($"UserRole dengan ID '{userRoleId}' tidak ditemukan.");

                    // 🔹 Validasi unik (case-insensitive)
                    if (await _context.Users.AnyAsync(u => u.Username.ToLower() == createUserDto.Username.ToLower()))
                        throw new ArgumentException($"Username '{createUserDto.Username}' sudah ada.");

                    if (await _context.Users.AnyAsync(u => u.Email.ToLower() == createUserDto.Email.ToLower()))
                        throw new ArgumentException($"Email '{createUserDto.Email}' sudah ada.");

                    if (string.IsNullOrWhiteSpace(createUserDto.Password))
                        throw new ArgumentException("Password tidak boleh kosong.");

                    var user = _mapper.Map<User>(createUserDto);
                    user.UserRoleId = userRole.Id;
                    user.IsActivated = true;
                    user.CreatedAt = DateTime.UtcNow;

                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    _logger.LogInformation("✅ User '{Username}' created successfully (ID={Id}).", user.Username, user.Id);
                    return _mapper.Map<UserDto>(user);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }



        // Update existing user
        public async Task<UserDto> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    var existingUser = await _context.Users.FindAsync(id)
                        ?? throw new KeyNotFoundException($"User dengan ID '{id}' tidak ditemukan.");

                    // 🔹 Validasi unik (case-insensitive)
                    if (await _context.Users.AnyAsync(u => u.Email.ToLower() == updateUserDto.Email.ToLower() && u.Id != id))
                        throw new ArgumentException($"Email '{updateUserDto.Email}' sudah ada.");

                    if (await _context.Users.AnyAsync(u => u.Username.ToLower() == updateUserDto.Username.ToLower() && u.Id != id))
                        throw new ArgumentException($"Username '{updateUserDto.Username}' sudah ada.");

                    // 🔹 Update field
                    existingUser.Username = updateUserDto.Username ?? existingUser.Username;
                    existingUser.Email = updateUserDto.Email ?? existingUser.Email;
                    existingUser.IsActivated = updateUserDto.IsActivated;
                    existingUser.UserRoleId = updateUserDto.UserRoleId ?? existingUser.UserRoleId;
                    existingUser.UpdatedAt = DateTime.UtcNow;

                    if (!string.IsNullOrWhiteSpace(updateUserDto.Password))
                        existingUser.Password = updateUserDto.Password;

                    _context.Users.Update(existingUser);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    _logger.LogInformation("✅ User '{Username}' updated successfully (ID={Id}).", existingUser.Username, existingUser.Id);
                    return _mapper.Map<UserDto>(existingUser);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }


        // Soft delete user
        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                var user = await _context.Users
                .FirstAsync(p => p.Id == id);
            if (user == null)
            {
                return false; 
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();
                _logger.LogInformation("User with ID {UserId} soft deleted.", user.Id);
                return true;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database update error occurred while soft deleting user with ID {UserId}.", id);
                throw new InvalidOperationException($"Failed to soft delete user with ID {id}. Database update error.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database connection/operation error occurred while soft deleting user with ID {UserId}.", id);
                throw new InvalidOperationException($"A database error occurred while trying to soft delete user with ID {id}.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while soft deleting user with ID {UserId}.", id);
                throw new InvalidOperationException($"An unexpected error occurred while soft deleting user with ID {id}.", ex);
            }

        }
    }
}
