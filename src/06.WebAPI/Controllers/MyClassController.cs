using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MediatR;
using MyApp.Features.MyClasses.Queries;
using MyApp.WebAPI.Models;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "RequireUserRole")]
    public class MyClassController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<MyClassController> _logger;

        public MyClassController(IMediator mediator, ILogger<MyClassController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetMyClasses()
        {
            try
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdClaim))
                {
                    _logger.LogWarning("Unauthorized access attempt detected. Missing user ID claim.");
                    return Unauthorized(ApiResponse<object>.ErrorResult("User not authorized or token invalid."));
                }

                var userId = int.Parse(userIdClaim);
                _logger.LogInformation("User {UserId} requested their MyClasses.", userId);

                var result = await _mediator.Send(new GetMyClassesQuery(userId));

                return Ok(ApiResponse<object>.SuccessResult(result, "My classes retrieved successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching MyClasses");
                return StatusCode(500, ApiResponse<object>.ErrorResult("An internal error occurred."));
            }
        }
    }
}
