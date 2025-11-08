using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Features.Categories.Commands;
using MyApp.WebAPI.Features.Categories.Queries;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(IMediator mediator, ILogger<CategoryController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // ========== GET ALL ==========
        [HttpGet]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<CategoryDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResponse<IEnumerable<CategoryDto>>>> GetCategories([FromQuery] CategoryQueryParameters parameters)
        {
            var query = new GetCategoriesQuery(parameters);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        // ========== GET BY ID ==========
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetCategory(int id)
        {
            var query = new GetCategoryByIdQuery(id);
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<CategoryDto>.SuccessResult(result));
        }

        // ========== CREATE ==========
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status201Created)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            var command = new CreateCategoryCommand(createCategoryDto);
            var created = await _mediator.Send(command);

            var response = ApiResponse<CategoryDto>.SuccessResult(created, "Category created successfully");
            return CreatedAtAction(nameof(GetCategory), new { id = created.CategoryId }, response);
        }

        // ========== UPDATE ==========
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> UpdateCategory(int id, UpdateCategoryDto updateDto)
        {
            var command = new UpdateCategoryCommand(id, updateDto);
            var updated = await _mediator.Send(command);

            return Ok(ApiResponse<CategoryDto>.SuccessResult(updated, "Category updated successfully"));
        }

        // ========== DELETE ==========
        [Authorize(Policy = "RequireAdminRole")]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var command = new DeleteCategoryCommand(id);
            var success = await _mediator.Send(command);

            if (!success)
            {
                // Jika category tidak ditemukan
                var response = new ApiResponse<string>
                {
                    Success = false,
                    Message = $"Category with ID {id} not found.",
                    Data = null
                };
                return NotFound(response);
            }

            // Jika berhasil dihapus
            return NoContent();
        }
    }
}
