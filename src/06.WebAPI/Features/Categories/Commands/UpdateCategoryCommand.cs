using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    // ✅ Command untuk memperbarui kategori
    public class UpdateCategoryCommand : IRequest<CategoryDto?>
    {
        public int Id { get; }
        public UpdateCategoryDto Dto { get; }

        public UpdateCategoryCommand(int id, UpdateCategoryDto dto)
        {
            Id = id;
            Dto = dto;
        }
    }

    // ✅ Handler
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, CategoryDto?>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateCategoryCommandHandler> _logger;

        public UpdateCategoryCommandHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<UpdateCategoryCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto?> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            var dto = request.Dto;

            try
            {
                _logger.LogInformation("Attempting to update category with ID {CategoryId}", id);

                var existingCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == id, cancellationToken);

                if (existingCategory == null)
                {
                    _logger.LogWarning("Category with ID {CategoryId} not found for update", id);
                    return null;
                }

                // 🧩 Cek apakah ada perubahan termasuk status aktif
                if (existingCategory.CategoryName == dto.CategoryName &&
                    existingCategory.Description == dto.Description &&
                    existingCategory.ImageUrl == dto.ImageUrl &&
                    existingCategory.IsActivated == dto.IsActivated)
                {
                    _logger.LogWarning("No changes detected for category with ID {CategoryId}", id);
                    throw new InvalidOperationException("Tidak ada perubahan yang terdeteksi.");
                }

                // 🔄 Mapping manual agar tidak mengubah ID atau CreatedAt
                existingCategory.CategoryName = dto.CategoryName;
                existingCategory.Description = dto.Description;
                existingCategory.IsActivated = dto.IsActivated;
                existingCategory.ImageUrl = dto.ImageUrl;
                existingCategory.UpdatedAt = DateTime.UtcNow;

                // validasi duplikat
                var normalizedName = dto.CategoryName?.Trim().ToLower() ?? string.Empty;

                var duplicateCategory = await _context.Categories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.CategoryName.Trim().ToLower() == normalizedName &&
                        c.CategoryId != id,
                        cancellationToken);

                if (duplicateCategory != null)
                {
                    _logger.LogWarning("Duplicate category name detected: {CategoryName}", dto.CategoryName);
                    throw new InvalidOperationException(
                        $"Nama kategori '{dto.CategoryName.Trim()}' sudah digunakan oleh kategori lain.");
                }

                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Category with ID {CategoryId} updated successfully", id);

                return _mapper.Map<CategoryDto>(existingCategory);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "EF Core update error occurred while updating category with ID {CategoryId}", id);

                var innerMessage = dbEx.InnerException?.Message?.ToLower() ?? string.Empty;

                // 🔍 Deteksi duplikasi (SQL Server, SQLite, PostgreSQL)
                if (innerMessage.Contains("duplicate") ||
                    innerMessage.Contains("unique") ||
                    innerMessage.Contains("constraint"))
                {
                    throw new InvalidOperationException($"Nama kategori '{dto.CategoryName}' sudah digunakan oleh kategori lain.", dbEx);
                }

                // Pesan umum untuk error lainnya
                throw new InvalidOperationException($"Terjadi kesalahan saat memperbarui kategori dengan ID {id}.", dbEx);
            }
            catch (DbException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while updating category with ID {CategoryId}", id);
                throw new InvalidOperationException($"Database error occurred while updating category with ID {id}.", dbEx);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while updating category with ID {CategoryId}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while updating category with ID {CategoryId}", id);
                throw new InvalidOperationException($"An unexpected error occurred while updating category with ID {id}.", ex);
            }
        }
    }
}
