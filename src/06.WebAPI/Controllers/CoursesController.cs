using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.Features.Courses.Commands;
using MyApp.Features.Courses.Queries;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(IMediator mediator, ILogger<CoursesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // ✅ GET: api/courses?pageNumber=1&pageSize=10
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CourseDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<IEnumerable<CourseDto>>>> GetCourses([FromQuery] CourseQueryParameters parameters)
        {
            _logger.LogInformation("Fetching courses with parameters: {@Parameters}", parameters);

            var result = await _mediator.Send(new GetCoursesQuery(parameters));

            _logger.LogInformation("Fetched {Count} courses successfully", result.Data.Count());

            return Ok(result);
        }

        // ✅ GET: api/courses/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CourseDto>>> GetCourse(int id)
        {
            _logger.LogInformation("Fetching course with ID {CourseId}", id);

            var result = await _mediator.Send(new GetCourseByIdQuery(id));

            if (result == null)
            {
                _logger.LogWarning("Course with ID {CourseId} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
            }

            _logger.LogInformation("Course with ID {CourseId} retrieved successfully", id);
            return Ok(ApiResponse<CourseDto>.SuccessResult(result));
        }

        // ✅ POST: api/courses
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<CourseDto>>> CreateCourse(CreateCourseDto createCourseDto)
        {
            try
            {
                _logger.LogInformation("Attempting to create new course: {@CourseData}", createCourseDto);

                var result = await _mediator.Send(new CreateCourseCommand(createCourseDto));

                _logger.LogInformation("Course created successfully with ID {CourseId}", result.Id);

                var response = ApiResponse<CourseDto>.SuccessResult(result, "Course created successfully");
                return CreatedAtAction(nameof(GetCourse), new { id = result.Id }, response);
            }
            catch (ArgumentException ex)
            {
                var response = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status409Conflict);
                return Conflict(response);
            }
        }

        // ✅ PUT: api/courses/{id}
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CourseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CourseDto>>> UpdateCourse(int id, [FromBody] UpdateCourseDto updateCourseDto)
        {
            try
            {
                _logger.LogInformation("Updating course with ID {CourseId}", id);

                var result = await _mediator.Send(new UpdateCourseCommand(id, updateCourseDto));

                if (result == null)
                {
                    _logger.LogWarning("Failed to update course with ID {CourseId} because it was not found", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
                }

                _logger.LogInformation("Course with ID {CourseId} updated successfully", id);
                return Ok(ApiResponse<CourseDto>.SuccessResult(result, "Course updated successfully"));
            }
            catch (ArgumentException ex)
            {
                var response = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status409Conflict);
                return Conflict(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating course {CourseId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("Terjadi kesalahan internal server"));
            }
        }


        // ✅ DELETE: api/courses/{id}
        [Authorize(Policy = "RequireAdminRole")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete course with ID {CourseId}", id);

                var deleted = await _mediator.Send(new DeleteCourseCommand(id));

                if (!deleted)
                {
                    _logger.LogWarning("Failed to delete course with ID {CourseId} because it was not found", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Course with ID {id} not found"));
                }

                _logger.LogInformation("Course with ID {CourseId} deleted successfully", id);
                // return Ok(ApiResponse<object>.SuccessResult(null, "Course berhasil dihapus."));
                return NoContent();

            }
            catch (InvalidOperationException ex)
            {
                // Dikirim jika course sudah punya transaksi
                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while deleting course ID {CourseId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResult("Terjadi kesalahan internal server"));
            }
        }
    }
}
