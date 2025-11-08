using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Models;
using MyApp.WebAPI.DTOs;
using System.Security.Claims;
using MyApp.WebAPI.Services;

namespace MyApp.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckoutController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CheckoutController> _logger;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public CheckoutController(ApplicationDbContext context, ILogger<CheckoutController> logger, IEmailService emailService, IConfiguration configuration)
        {
            _context = context;
            _logger = logger;
            _configuration = configuration;
            _emailService = emailService;
        }

        // ================= ADD TO CART ===================
        [HttpPost("cart/add")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                return NotFound(ApiResponse<object>.ErrorResult("Course not found"));

            var alreadyBought = await _context.MyClasses
                .AnyAsync(mc => mc.UserId == userId
                     && mc.CourseId == dto.CourseId
                     && mc.CourseScheduleId == dto.ScheduleId);

            if (alreadyBought)
                return BadRequest(ApiResponse<object>.ErrorResult("Kelas dengan jadwal ini sudah pernah dibeli."));

            var existingCart = await _context.Carts
                .FirstOrDefaultAsync(c => c.UserId == userId && c.CourseId == dto.CourseId && c.InvoiceId == null);

            if (existingCart != null)
                return BadRequest(ApiResponse<object>.ErrorResult("Course already in cart"));

            var cart = new Cart
            {
                UserId = userId,
                CourseId = dto.CourseId,
                ScheduleId = dto.ScheduleId,
                CategoryId = course.CategoryId,
                IsSelected = dto.IsSelected
            };

            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<object>.SuccessResult(new { cart.CartId }, "Added to cart"));
        }

        // ================= VIEW CART ===================
        [HttpGet("cart")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<IActionResult> GetCart()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var carts = await _context.Carts
                .Where(c => c.UserId == userId && c.InvoiceId == null)
                .Include(c => c.Course)
                    .ThenInclude(course => course.Category)
                .Include(c => c.CourseSchedule)
                .Select(c => new
                {
                    c.CartId,
                    c.Course.Category.CategoryName,
                    c.Course.CourseName,
                    ScheduleDate = c.CourseSchedule != null ? c.CourseSchedule.ScheduleDate : (DateTime?)null,
                    c.Course.ImageUrl,
                    c.Course.CoursePrice,
                    c.IsSelected
                })
                .ToListAsync();

            if (!carts.Any())
                return NotFound(ApiResponse<object>.ErrorResult("Cart is empty"));

            var total = carts.Where(c => c.IsSelected).Sum(c => c.CoursePrice);

            return Ok(ApiResponse<object>.SuccessResult(new { carts, totalPrice = total }));
        }

        // ================= UPDATE CART SELECTION ===================
        [HttpPut("cart/select/batch")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<IActionResult> UpdateCartSelectionBatch([FromBody] List<UpdateCartSelectionDto> dtos)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (dtos == null || !dtos.Any())
                return BadRequest(ApiResponse<object>.ErrorResult("No data provided"));

            int updatedCount = 0;
            var notFoundIds = new List<int>();

            foreach (var dto in dtos)
            {
                var cart = await _context.Carts
                    .FirstOrDefaultAsync(c => c.CartId == dto.CartId && c.UserId == userId);

                if (cart == null)
                {
                    notFoundIds.Add(dto.CartId);
                    continue;
                }

                cart.IsSelected = dto.IsSelected;
                updatedCount++;
            }

            if (updatedCount > 0)
                await _context.SaveChangesAsync();

            if (notFoundIds.Count > 0 && updatedCount == 0)
                return NotFound(ApiResponse<object>.ErrorResult($"No carts found for provided IDs: {string.Join(", ", notFoundIds)}"));

            return Ok(ApiResponse<object>.SuccessResult(new { updatedCount, notFoundIds }, "Cart selection updated"));
        }

        // ================= DELETE CART ITEM ===================
        [HttpDelete("cart/{cartId}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<IActionResult> DeleteCartItem(int cartId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CartId == cartId && c.UserId == userId);
            if (cart == null)
                return NotFound(ApiResponse<object>.ErrorResult("Cart item not found"));

            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse<object>.SuccessResult(null, "Cart item deleted"));
        }

        // ================= CHECKOUT ===================
        [HttpPost("checkout")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var strategy = _context.Database.CreateExecutionStrategy();
            ApiResponse<object>? response = null;

            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    var carts = await _context.Carts
                        .Where(c => c.UserId == userId && c.InvoiceId == null && c.IsSelected)
                        .Include(c => c.Course)
                        .ToListAsync();

                    if (!carts.Any())
                    {
                        response = ApiResponse<object>.ErrorResult("No selected courses in cart");
                        return;
                    }

                    var totalAmount = carts.Sum(c => c.Course.CoursePrice);
                    var itemCount = carts.Count;

                    var invoice = new Invoice
                    {
                        UserId = userId,
                        PaymentId = dto.PaymentId,
                        TotalPaid = totalAmount,
                        ItemCount = itemCount,
                        InvoiceDate = DateTime.UtcNow
                    };

                    _context.Invoices.Add(invoice);
                    await _context.SaveChangesAsync();

                    foreach (var cart in carts)
                        cart.InvoiceId = invoice.InvoiceId;

                    var myClasses = carts.Select(cart => new MyClass
                    {
                        UserId = userId,
                        CourseId = cart.CourseId,
                        EnrolledAt = DateTime.UtcNow,
                        CourseScheduleId = cart.ScheduleId
                    }).ToList();
                    

                    _context.MyClasses.AddRange(myClasses);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    // === KIRIM EMAIL KONFIRMASI ===
                    var user = await _context.Users.FindAsync(userId);
                    if (user != null && !string.IsNullOrEmpty(user.Email))
                    {
                        var subject = "Pembayaran Berhasil - " + _configuration["ClientSettings:AppName"];
                        var frontendUrl = _configuration["ClientSettings:FrontendUrl"];
                        var invoiceLink = $"{frontendUrl}/detail-invoice/{invoice.InvoiceId}";
                        var body = $@"
        <div style='font-family:Arial, sans-serif; line-height:1.6; color:#333;'>
            <h2 style='color:#4CAF50;'>Halo {user.Username},</h2>
            <p>Terima kasih telah melakukan pembayaran.</p>

            <table style='border-collapse:collapse;'>
                <tr>
                    <td><strong>Invoice ID:</strong></td>
                    <td>{invoice.InvoiceId}</td>
                </tr>
                <tr>
                    <td><strong>Total:</strong></td>
                    <td>Rp {totalAmount:N0}</td>
                </tr>
                <tr>
                    <td><strong>Tanggal:</strong></td>
                    <td>{invoice.InvoiceDate:dd MMM yyyy}</td>
                </tr>
            </table>

            <p>Anda dapat melihat detail transaksi Anda dengan mengklik tombol di bawah ini:</p>
            
            <p>
                <a href='{invoiceLink}' 
                   style='display:inline-block; padding:10px 18px; background-color:#4CAF50; color:white; text-decoration:none; border-radius:5px;'>
                   Lihat Detail Invoice
                </a>
            </p>

            <br/>
            <p>Salam hangat,<br/><strong>{_configuration["ClientSettings:AppName"]} Team</strong></p>
        </div>";

                        try
                        {
                            await _emailService.SendEmailAsync(user.Email, subject, body);
                        }
                        catch (Exception emailEx)
                        {
                            _logger.LogError(emailEx, "Gagal mengirim email konfirmasi ke {Email}", user.Email);
                        }
                    }

                    response = ApiResponse<object>.SuccessResult(new
                    {
                        invoice.InvoiceId,
                        totalPaid = totalAmount,
                        itemCount
                    }, "Checkout successful");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "Checkout transaction failed for UserId={UserId}", userId);
                    throw;
                }
            });

            return Ok(response);
        }

        // ================= VIEW INVOICES ===================
        [HttpGet("invoice")]
        [Authorize]
        public async Task<IActionResult> GetInvoices()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("ADMIN");

            var invoicesQuery = _context.Invoices
                .Include(i => i.User)
                .AsQueryable();

            if (!isAdmin)
            {
                invoicesQuery = invoicesQuery.Where(i => i.UserId == userId);
            }

            var invoices = await invoicesQuery
                .OrderByDescending(i => i.InvoiceDate)
                .Select(i => new
                {
                    i.InvoiceId,
                    i.UserId,
                    Username = i.User.Username,
                    i.TotalPaid,
                    i.ItemCount,
                    i.InvoiceDate
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.SuccessResult(invoices, "Invoices retrieved successfully"));
        }

        // ================= VIEW INVOICE DETAIL ===================
        [HttpGet("invoice/detail/{invoiceId}")]
        [Authorize]
        public async Task<IActionResult> GetInvoiceDetail(int invoiceId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var isAdmin = User.IsInRole("ADMIN");

            var invoice = await _context.Invoices
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);

            if (invoice == null)
                return NotFound(ApiResponse<object>.ErrorResult("Invoice not found"));

            if (!isAdmin && invoice.UserId != userId)
                return Forbid(); // USER hanya bisa lihat miliknya sendiri

            var details = await _context.Carts
                .Where(c => c.InvoiceId == invoiceId)
                .Include(c => c.Course)
                .ThenInclude(c => c.Category)
                .Include(c => c.CourseSchedule)
                .Select(c => new
                {
                    c.InvoiceId,
                    c.Invoice.InvoiceDate,
                    c.Invoice.TotalPaid,
                    c.Course.CourseName,
                    Category = c.Course.Category.CategoryName,
                    Schedule = c.CourseSchedule.ScheduleDate,
                    Price = c.Course.CoursePrice
                })
                .ToListAsync();

            return Ok(ApiResponse<object>.SuccessResult(details, "Invoice detail retrieved"));
        }
    }
}
