using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;

namespace MyApp.WebAPI.Features.Categories.Commands
{
    // ✅ Command: Membuat kategori baru
    public class CreateCategoryCommand : IRequest<CategoryDto>
    {
        public CreateCategoryDto CreateCategoryDto { get; }

        public CreateCategoryCommand(CreateCategoryDto createCategoryDto)
        {
            CreateCategoryDto = createCategoryDto;
        }
    }

    // ✅ Handler: Eksekusi Command CreateCategory
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateCategoryCommandHandler> _logger;

        public CreateCategoryCommandHandler(
            ApplicationDbContext context,
            IMapper mapper,
            ILogger<CreateCategoryCommandHandler> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var dto = request.CreateCategoryDto;
            var normalizedName = dto.CategoryName?.Trim().ToLower() ?? string.Empty;

            try
            {
                _logger.LogInformation("Attempting to create new category: {CategoryName}", dto.CategoryName);

                // normalisasi input

                // cek kategori dengan nama yang sama
                var existingCategory = await _context.Categories
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c =>
                        c.CategoryName.Trim().ToLower() == normalizedName,
                        cancellationToken);

                if (existingCategory != null)
                {
                    _logger.LogWarning("Category '{CategoryName}' already exists.", existingCategory.CategoryName);
                    throw new InvalidOperationException(
                        $"Nama kategori '{existingCategory.CategoryName.Trim()}' sudah digunakan oleh kategori lain.");
                }


                // 🧩 Mapping CreateCategoryDto → Entity
                var category = _mapper.Map<Category>(dto);

                // 🕒 Tambahkan waktu otomatis (jika belum diisi)
                category.CreatedAt = DateTime.UtcNow;

                // ➕ Simpan ke database
                await _context.Categories.AddAsync(category, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Category '{CategoryName}' created successfully with ID {CategoryId}",
                    category.CategoryName, category.CategoryId);

                // 🔄 Mapping kembali ke DTO untuk response
                return _mapper.Map<CategoryDto>(category);
            }
            catch (DbUpdateException dbEx)
            {
                _logger.LogError(dbEx, "EF Core update error occurred while creating category '{CategoryName}'", dto.CategoryName);

                var innerMessage = dbEx.InnerException?.Message?.ToLower() ?? string.Empty;

                // Deteksi duplikasi berdasarkan pesan dari database (SQL Server / SQLite / PostgreSQL)
                if (innerMessage.Contains("duplicate") ||
                    innerMessage.Contains("unique") ||
                    innerMessage.Contains("constraint"))
                {
                    var existingCategory = await _context.Categories
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.CategoryName.Trim().ToLower() == normalizedName, cancellationToken);

                    if(existingCategory != null)
                    {
                        _logger.LogWarning("Category '{CategoryName}' already exists (from DB).", existingCategory.CategoryName);
                        throw new InvalidOperationException($"Nama kategori '{existingCategory.CategoryName.Trim()}' sudah digunakan oleh kategori lain.", dbEx);
                    }
                }

                throw new InvalidOperationException("Terjadi kesalahan saat menyimpan kategori ke database.", dbEx);
            }
            catch (DbException dbEx)
            {
                _logger.LogError(dbEx, "Database error occurred while creating category '{CategoryName}'", dto.CategoryName);
                throw new InvalidOperationException("Failed to create category due to a database connection error.", dbEx);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Invalid operation while creating category '{CategoryName}'", dto.CategoryName);
                if (ex.Message.Contains("sudah digunakan oleh kategori lain"))
                    throw;

                throw new InvalidOperationException("Terjadi kesalahan saat membuat kategori.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while creating category '{CategoryName}'", dto.CategoryName);
                throw new InvalidOperationException("An unexpected error occurred while creating category.", ex);
            }
        }
    }
}
