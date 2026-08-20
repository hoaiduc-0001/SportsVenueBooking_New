using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FootballFieldBooking_New.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            ILogger<PaymentController> logger)
        {
            _context = context;
            _environment = environment;
            _logger = logger;
        }

        // GET: Payment/UploadReceipt?bookingId=5
        public async Task<IActionResult> UploadReceipt(int bookingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.FootballField)
                    .ThenInclude(f => f.FieldType)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null) return NotFound();

            if (booking.Payment == null || booking.Payment.Method != PaymentMethod.BankTransfer)
            {
                TempData["Error"] = "Đơn này không sử dụng phương thức chuyển khoản!";
                return RedirectToAction("Details", "Bookings", new { id = bookingId });
            }

            // Nếu đã upload biên lai rồi
            if (!string.IsNullOrEmpty(booking.Payment.ReceiptImageUrl) && booking.Payment.IsPaid)
            {
                TempData["Info"] = "Bạn đã upload biên lai cho đơn này rồi.";
                return RedirectToAction("Details", "Bookings", new { id = bookingId });
            }

            ViewData["Title"] = "Upload biên lai chuyển khoản";
            return View(booking);
        }

        // POST: Payment/UploadReceipt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadReceipt(int bookingId, IFormFile receiptImage)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.FootballField)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId);

            if (booking == null) return NotFound();

            if (booking.Payment == null)
            {
                TempData["Error"] = "Không tìm thấy thông tin thanh toán!";
                return RedirectToAction("Details", "Bookings", new { id = bookingId });
            }

            // Validate file
            if (receiptImage == null || receiptImage.Length == 0)
            {
                TempData["Error"] = "Vui lòng chọn ảnh biên lai!";
                return RedirectToAction(nameof(UploadReceipt), new { bookingId });
            }

            // Validate file type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(receiptImage.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                TempData["Error"] = "Chỉ chấp nhận file ảnh (JPG, PNG, GIF, WebP)!";
                return RedirectToAction(nameof(UploadReceipt), new { bookingId });
            }

            // Validate file size (max 5MB)
            if (receiptImage.Length > 5 * 1024 * 1024)
            {
                TempData["Error"] = "Kích thước file không được vượt quá 5MB!";
                return RedirectToAction(nameof(UploadReceipt), new { bookingId });
            }

            try
            {
                // Create upload directory
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "receipts");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique filename
                var fileName = $"receipt_{bookingId}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await receiptImage.CopyToAsync(stream);
                }

                // Update payment record
                booking.Payment.ReceiptImageUrl = $"/uploads/receipts/{fileName}";
                booking.Payment.IsPaid = true;
                booking.Payment.PaymentDate = DateTime.Now;
                booking.Payment.Notes = (booking.Payment.Notes ?? "") + 
                    $" | Biên lai uploaded: {DateTime.Now:dd/MM/yyyy HH:mm}";

                // ✅ Tự động xác nhận đơn đặt sân
                booking.Status = BookingStatus.Confirmed;

                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Receipt uploaded for booking #{bookingId}. Booking auto-confirmed.");

                TempData["Success"] = "Upload biên lai thành công! Đơn đặt sân đã được xác nhận tự động.";
                return RedirectToAction("Details", "Bookings", new { id = bookingId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Error uploading receipt for booking #{bookingId}");
                TempData["Error"] = "Có lỗi khi upload biên lai. Vui lòng thử lại!";
                return RedirectToAction(nameof(UploadReceipt), new { bookingId });
            }
        }
    }
}
