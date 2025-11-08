using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using System.Data.Common;


namespace MyApp.WebAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;

        public CourseService(ApplicationDbContext context, IMapper mapper, ILogger<CourseService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }


        public async Task<PagedResponse<IEnumerable<CourseDto>>> GetCoursesAsync(CourseQueryParameters parameters)
        {
            try
            {
                var query = _context.Courses
                .Include(p => p.Category)
                .Include(p => p.CourseSchedule)
                .AsQueryable();

                if (!string.IsNullOrEmpty(parameters.Search))
                {
                    query = query.Where(p => p.CourseName.Contains(parameters.Search) ||
                                           p.Description.Contains(parameters.Search));
                }

                // Filter berdasarkan category ID
                if (parameters.CategoryId.HasValue)
                {
                    // HasValue check untuk nullable int - pastikan user provide category filter
                    query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);
                }

                // Filter berdasarkan minimum price
                if (parameters.MinPrice.HasValue)
                {
                    // Greater than or equal untuk minimum price threshold
                    query = query.Where(p => p.CoursePrice >= parameters.MinPrice.Value);
                }

                if (parameters.MaxPrice.HasValue)
                {
                    // Less than or equal untuk maximum price threshold
                    query = query.Where(p => p.CoursePrice <= parameters.MaxPrice.Value);
                }

                // ========== APPLY SORTING ==========

                // Switch expression untuk determine sorting logic berdasarkan SortBy parameter
                // Default sorting adalah by Name jika SortBy tidak dikenali
                query = parameters.SortBy.ToLower() switch
                {

                    // Sort by price
                    "price" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CoursePrice)  // Descending: mahal ke murah
                        : query.OrderBy(p => p.CoursePrice),           // Ascending: murah ke mahal

                    // Sort by created date
                    "createdat" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CreatedAt) // Descending: terbaru dulu
                        : query.OrderBy(p => p.CreatedAt),          // Ascending: terlama dulu

                    "name" => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.CourseName)   // Descending: Z to A
                        : query.OrderBy(p => p.CourseName),          // Ascending: A to Z

                    _ => parameters.SortDirection.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.Id)
                        : query.OrderBy(p => p.Id)
                };


                // ========== EXECUTE PAGINATION ==========

                // Count total records untuk pagination info (sebelum Skip/Take)
                var totalRecords = await query.CountAsync();

                // Apply pagination dengan Skip dan Take
                var courses = await query
                    .Skip((parameters.PageNumber - 1) * parameters.PageSize) // Skip records untuk previous pages
                    .Take(parameters.PageSize)                                // Take hanya sebanyak PageSize
                    .ToListAsync();


                // ========== CONVERT TO DTOs ==========

                // AutoMapper convert dari Course entities ke CourseDto objects
                // Mapping configuration ada di MappingProfile.cs
                var coursesDtos = _mapper.Map<IEnumerable<CourseDto>>(courses);

                // ========== CREATE PAGINATED RESPONSE ==========

                // Buat PagedResponse dengan pagination metadata
                return PagedResponse<IEnumerable<CourseDto>>.Create(
                    coursesDtos,                    // Data yang akan dikembalikan
                    parameters.PageNumber,          // Current page number
                    parameters.PageSize,            // Page size
                    totalRecords);
            }
            catch (DbException ex)
            {
                // Menangkap error koneksi atau query level database
                _logger.LogError(ex, "Database error occurred while fetching courses.");
                // Melempar InvalidOperationException untuk 500 Internal Server Error
                throw new InvalidOperationException("Failed to retrieve course list due to a database operation error.", ex);
            }
            catch (Exception ex)
            {
                // Menangkap error umum (termasuk InvalidOperationException dari EF Core wrapper)
                _logger.LogError(ex, "An unexpected error occurred in GetCoursesAsync.");
                throw new InvalidOperationException("Failed to retrieve course list", ex);
            }

        }


        /// <summary>
        /// Get product by ID
        /// </summary>
        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            try
            {
                var course = await _context.Courses
                .Include(p => p.Category)
                .Include(p => p.CourseSchedule)
                .FirstOrDefaultAsync(p => p.Id == id);

                return course != null ? _mapper.Map<CourseDto>(course) : null;
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database error occurred while fetching course with ID {CourseId}.", id);
                throw new InvalidOperationException($"Failed to retrieve course with ID {id} due to a database operation error.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in GetCourseByIdAsync for ID {CourseId}.", id);
                throw new InvalidOperationException($"An unexpected error occurred while retrieving course with ID {id}.", ex);
            }

        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            try
            {
                // Validate category exists
                var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == createCourseDto.CategoryId);
                if (!categoryExists)
                {
                    throw new ArgumentException($"Category with ID {createCourseDto.CategoryId} does not exist");
                }

                var course = _mapper.Map<Course>(createCourseDto);

                // Tambahkan jadwal (ScheduleDate)
                if (createCourseDto.ScheduleDates != null && createCourseDto.ScheduleDates.Any())
                {
                    course.CourseSchedule = createCourseDto.ScheduleDates
                        .Select(date => new CourseSchedule
                        {
                            ScheduleDate = date
                        }).ToList();
                }

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                // Reload with category for DTO mapping
                await _context.Entry(course).Reference(p => p.Category).LoadAsync();
                await _context.Entry(course).Collection(p => p.CourseSchedule).LoadAsync();

                _logger.LogInformation("Product created: {CourseName} with ID: {Id}",
                    course.CourseName, course.Id);

                return _mapper.Map<CourseDto>(course);
            }
            catch (ArgumentException)
            {
                // Melempar kembali ArgumentException yang sudah ada (400 Bad Request)
                throw;
            }
            catch (DbUpdateException ex)
            {
                // Menangkap error saat menyimpan perubahan (constraint violation, dsb.)
                _logger.LogError(ex, "Database update error occurred while creating course: {CourseName}.", createCourseDto.CourseName);
                throw new InvalidOperationException($"Failed to create course. Database constraint or internal error occurred.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database connection/operation error occurred while creating course: {CourseName}.", createCourseDto.CourseName);
                throw new InvalidOperationException($"A database error occurred while trying to create course.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while creating course: {CourseName}.", createCourseDto.CourseName);
                throw new InvalidOperationException("An unexpected error occurred while creating the course.", ex);
            }
        }

        public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto)
        {
            try
            {
                // Join to include Category data
                var course = await _context.Courses
                    .Include(p => p.CourseSchedule)
                    
                    .Include(p => p.Category)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (course == null)
                {
                    return null; // Course not found
                }

                // Validate category exists
                if (updateCourseDto.CategoryId != course.CategoryId) // Only check if category is changed
                {
                    var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == updateCourseDto.CategoryId);
                    if (!categoryExists)
                    {
                        throw new ArgumentException($"Category with ID {updateCourseDto.CategoryId} does not exist");
                    }
                }

                // Map updated fields from DTO to entity
                _mapper.Map(updateCourseDto, course);
                course.UpdatedAt = DateTime.UtcNow; // Update timestamp

                //if (updateCourseDto.ScheduleDates != null)
                //{
                //    // Hapus semua jadwal lama
                //    _context.CourseSchedules.RemoveRange(course.CourseSchedule);

                //    // Tambahkan jadwal baru
                //    course.CourseSchedule = updateCourseDto.ScheduleDates
                //        .Select(date => new CourseSchedule
                //        {
                //            CourseId = course.Id,
                //            ScheduleDate = date
                //        }).ToList();
                //}

                // Save changes to database
                await _context.SaveChangesAsync();

                await _context.Entry(course).Reference(p => p.Category).LoadAsync();
                //await _context.Entry(course).Collection(p => p.CourseSchedule).LoadAsync();

                _logger.LogInformation("Course updated: {CourseName} with ID: {Id}",
                    course.CourseName, course.Id);

                return _mapper.Map<CourseDto>(course);
            }
            catch (ArgumentException)
            {
                // Melempar kembali ArgumentException yang sudah ada (400 Bad Request)
                throw;
            }
            catch (DbUpdateException ex)
            {
                // Menangkap error saat menyimpan perubahan (constraint violation, dsb.)
                _logger.LogError(ex, "Database update error occurred while updating course with ID {CourseId}.", id);
                throw new InvalidOperationException($"Failed to update course with ID {id}. Database constraint or internal error occurred.", ex);
            }
            catch (DbException ex)
            {
                _logger.LogError(ex, "Database connection/operation error occurred while updating course with ID {CourseId}.", id);
                throw new InvalidOperationException($"A database error occurred while trying to update course with ID {id}.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while updating course with ID {CourseId}.", id);
                throw new InvalidOperationException($"An unexpected error occurred while updating the course with ID {id}.", ex);
            }


        }


        // Delete product by ID
        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var course = await _context.Courses
                    .FirstAsync(p => p.Id == id);
                if (course == null)
                {
                    return false; // Course not found
                }
                //_context.CourseSchedules.RemoveRange(course.CourseSchedule);
                _context.Courses.Remove(course);

                await _context.SaveChangesAsync();
                _logger.LogInformation("Course deleted with ID: {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting course with ID {CourseId}.", id);
                throw new InvalidOperationException($"Failed to delete course with ID {id}.", ex);
            }

        }
    }
}
