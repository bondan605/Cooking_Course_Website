using Microsoft.AspNetCore.Mvc;
using MyApp.WebAPI.DTOs;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.Services;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using MyApp.WebAPI.Features.PaymentMethods.Queries;
using MyApp.WebAPI.Features.PaymentMethods.Commands;

namespace MyApp.WebAPI.Controllers
{
    [ApiController] // Attribute yang mengaktifkan automatic model validation dan API-specific behaviors
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PaymentMethodsController> _logger;


        public PaymentMethodsController(IMediator mediator, ILogger<PaymentMethodsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        // Get all paymentmethods with pagination and filtering
        [HttpGet] // HTTP GET method
        [ProducesResponseType(typeof(PagedResponse<IEnumerable<PaymentMethodDto>>), StatusCodes.Status200OK)] // Swagger documentation
        public async Task<ActionResult<PagedResponse<IEnumerable<PaymentMethodDto>>>> GetPaymentMethods([FromQuery] PaymentMethodQueryParameters parameters)
        {
            _logger.LogInformation("Received request to get payment methods with parameters: {@Parameters}", parameters);

            var result = await _mediator.Send(new GetPaymentMethodsQuery(parameters));

            _logger.LogInformation("Fetched {Count} payment methods succesfully", result.Data.Count());

            // Return 200 OK dengan paginated response
            return Ok(result);
        }



        // Get paymentmethod by ID
        [HttpGet("{id}")] // Route template dengan parameter: api/products/{id}
        [ProducesResponseType(StatusCodes.Status200OK)] // Success response type
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)] // Error response type
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> GetPaymentMethod(int id)
        {
            _logger.LogInformation("Received request to get payment method with ID: {Id}", id);

            var paymentMethod = await _mediator.Send(new GetPaymentMethodByIdQuery(id));

            if (paymentMethod == null)
            {
                _logger.LogWarning("Payment Method with ID: {Id} not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Payment Method with ID {id} not found"));
            }

            _logger.LogInformation("Fetched Payment Method with ID: {Id} successfully", id);

            return Ok(ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod));
        }


        // create payment method
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<PaymentMethodDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> CreatePaymentMethod(CreatePaymentMethodDto createPaymentMethodDto)
        {
            try
            {
                _logger.LogInformation("Attempting to create new payment method: {@PaymentData}", createPaymentMethodDto);

                var paymentMethod = await _mediator.Send(new CreatePaymentMethodCommand(createPaymentMethodDto));
                
                _logger.LogInformation("Payment Method created successfully with ID: {Id}", paymentMethod.Id);

                var response = ApiResponse<PaymentMethodDto>.SuccessResult(paymentMethod, "Payment Method created successfully");

                return CreatedAtAction(nameof(GetPaymentMethod), new { id = paymentMethod.Id }, response);
            }
            catch (ArgumentException ex) 
            {
                var response = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status409Conflict);
                return Conflict(response);
            }
            catch (InvalidOperationException ex)
            {
                // Menangkap ArgumentException yang dilempar oleh Service karena duplikasi nama.
                var errorResponse = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status400BadRequest);
                return BadRequest(errorResponse);
            }
        }

        // update payment method
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<PaymentMethodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<PaymentMethodDto>>> UpdatePaymentMethod(int id, UpdatePaymentMethodDto updatePaymentMethodDto)
        {
            try
            {
                _logger.LogInformation("Attempting to update Payment Method with ID: {Id} using data: {@UpdatePaymentData}", id, updatePaymentMethodDto);

                var updatedPaymentMethod = await _mediator.Send(new UpdatePaymentMethodCommand(id, updatePaymentMethodDto));

                if (updatedPaymentMethod == null)
                {
                    _logger.LogWarning("Payment Method with ID: {Id} not found for update", id);
                    return NotFound(ApiResponse<object>.ErrorResult($"Payment Method with ID {id} not found"));
                }

                _logger.LogInformation("Payment Method with ID: {Id} updated successfully", id);
                return Ok(ApiResponse<PaymentMethodDto>.SuccessResult(updatedPaymentMethod, "Payment Method updated successfully"));
            }
            catch (ArgumentException ex)
            {
                var response = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status409Conflict);
                return Conflict(response);
            }
            catch (InvalidOperationException ex)
            {
                var errorResponse = ApiResponse<object>.ErrorResult(ex.Message, StatusCodes.Status400BadRequest);
                return BadRequest(errorResponse);
            }
        }

        // delete payment method
        [Authorize(Policy = "RequireAdminRole")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePaymentMethod(int id)
        {
            _logger.LogInformation("Attempting to delete Payment Method with ID: {Id}", id);

            var deleted = await _mediator.Send(new DeletePaymentMethodCommand(id));

            if (!deleted)
            {
                _logger.LogError("Failed to delete payment method with ID: {Id}  because it was not found", id);
                return NotFound(ApiResponse<object>.ErrorResult($"Payment Method with ID {id} not found"));
            }
            return NoContent();
        }


    }
}
