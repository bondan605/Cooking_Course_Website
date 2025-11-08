using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using MediatR;
using MyApp.WebAPI.Features.Users.Queries;
using MyApp.WebAPI.Features.Users.Commands;


namespace MyApp.WebAPI.Controllers
{
    [ApiController] // Attribute yang mengaktifkan automatic model validation dan API-specific behaviors
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMediator _mediator;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, IMediator mediator, ILogger<UserController> logger)
        {
            _userService = userService;
            _mediator = mediator;
            _logger = logger;
        }


        // Get all users with pagination and filtering
        [HttpGet] // HTTP GET method
        [Authorize(Policy = "RequireAdminRole")]
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<UserDto>>), StatusCodes.Status200OK)] // Swagger documentation
        public async Task<ActionResult<PagedResponse<IEnumerable<UserDto>>>> GetUsers([FromQuery] UserQueryParameters parameters)
        {
            var result = await _mediator.Send(new GetUsersQuery(parameters));

            // Return 200 OK dengan paginated response
            return Ok(result);
        }


        // Get user by ID
        [HttpGet("{id}")] // Route template dengan parameter: api/products/{id}
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)] // Success response type
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)] // Error response type
        public async Task<ActionResult<ApiResponse<UserDto>>> GetUser(int id)
        {
            // Service akan return null jika user tidak ditemukan
            var user = await _mediator.Send(new GetUsersByIdQuery(id));

            // Cek apakah user ditemukan
            if (user == null)
            {
                // ApiResponse.ErrorResult membuat response wrapper yang standar
                return NotFound(ApiResponse<object>.ErrorResult($"User with ID {id} not found"));
            }

            // Return 200 OK dengan product data yang di-wrap dalam ApiResponse
            return Ok(ApiResponse<UserDto>.SuccessResult(user));
        }


        // create user
        [HttpPost]
        [Authorize(Policy = "RequireAdminRole")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<UserDto>>> CreateUser(CreateUserDto createUserDto)
        {
            try
            {
                var user = await _mediator.Send(new CreateUserCommand(createUserDto));
                var response = ApiResponse<UserDto>.SuccessResult(user, "User created successfully");
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, response);
            }
            catch (ArgumentException ex)
            {
                // kirim 409 jika duplikat email
                if (ex.Message.Contains("already exists"))
                    return Conflict(ApiResponse<object>.ErrorResult(ex.Message));

                return BadRequest(ApiResponse<object>.ErrorResult(ex.Message));
            }
            catch (Exception ex)
            {
                // log dan kirim internal error
                _logger.LogError(ex, "Unexpected error creating user.");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    ApiResponse<object>.ErrorResult("Internal server error."));
            }
        }


        //update user
        [HttpPut("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<UserDto>>> UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            _logger.LogInformation("📥 UpdateUser called for ID: {Id}", id);
            _logger.LogDebug("📋 Received data: Username={Username}, Email={Email}, Password={PasswordStatus}, IsActivated={IsActivated}, RoleId={RoleId}",
                updateUserDto.Username,
                updateUserDto.Email,
                string.IsNullOrWhiteSpace(updateUserDto.Password) ? "EMPTY" : "PROVIDED",
                updateUserDto.IsActivated,
                updateUserDto.UserRoleId);
            var user = await _mediator.Send(new UpdateUserCommand(id, updateUserDto));
            if (user == null)
            {
                return NotFound(ApiResponse<object>.ErrorResult($"User with ID {id} not found"));
            }
            var response = ApiResponse<UserDto>.SuccessResult(user, "User updated successfully");
            return Ok(response);
        }

        // delete user
        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteUser(int id)
        {
            // Memanggil metode soft delete dari service
            bool isDeleted = await _mediator.Send(new DeleteUserCommand(id));

            if (isDeleted)
            {
                // 204 No Content: Standar HTTP response untuk DELETE yang sukses
                return NoContent();
            }

            var exists = await _mediator.Send(new GetUsersByIdQuery(id));
            if (exists == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            // Jika user ada tapi gagal terhapus (misal ada error DB lain yang tidak di-throw), 
            _logger.LogError("Failed to  delete user with ID {UserId} despite existing.", id);
            return StatusCode(StatusCodes.Status500InternalServerError, "Failed to deactivate user due to an internal error.");
        }



    }
}
