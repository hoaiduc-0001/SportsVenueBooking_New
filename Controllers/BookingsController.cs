using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using FootballFieldBooking_New.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FootballFieldBooking_New.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(
            ApplicationDbContext context,
            IEmailService emailService,
            UserManager<IdentityUser> userManager,
            ILogger<BookingsController> logger)
        {
            _context = context;
            _emailService = emailService;
            _userManager = userManager;
            _logger = logger;
        }

        // ✅ FIXED: GET: Bookings - Add filter & sort support
        public async Task<IActionResult> Index(string status = "", string sortBy = "")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var query = _context.Bookings
                .Include(b => b.FootballField)
                    .ThenInclude(f => f.FieldType)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .Where(b => b.UserId == userId)
                .AsQueryable();

            // ✅ Filter by status
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<BookingStatus>(status, out var statusEnum))
            {
                query = query.Where(b => b.Status == statusEnum);
            }

            // ✅ Sort
            query = sortBy switch
            {
                "newest" => query.OrderByDescending(b => b.BookingDate),
                "oldest" => query.OrderBy(b => b.BookingDate),
                "playdate" => query.OrderBy(b => b.PlayDate),
                _ => query.OrderByDescending(b => b.BookingDate)
            };

            var bookings = await query.ToListAsync();

            ViewData["Title"] = "Lịch sử đặt sân";
            ViewBag.PendingCount = bookings.Count(b => b.Status == BookingStatus.Pending);
            ViewBag.ConfirmedCount = bookings.Count(b => b.Status == BookingStatus.Confirmed);

            // ✅ Set ViewData for maintaining filter state
            ViewData["CurrentStatus"] = status;
            ViewData["CurrentSort"] = sortBy;

            return View(bookings);
        }

        // GET: Bookings/Create
        public async Task<IActionResult> Create(int? fieldId)
        {
            if (fieldId == null)
            {
                TempData["Error"] = "Vui lòng chọn sân!";
                return RedirectToAction("Index", "FootballFields");
            }

            var field = await _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.TimeSlots)
                .FirstOrDefaultAsync(f => f.Id == fieldId);

            if (field == null)
            {
                TempData["Error"] = "Sân không tồn tại!";
                return RedirectToAction("Index", "FootballFields");
            }

            ViewData["Title"] = "Đặt sân - " + field.Name;
            ViewBag.Field = field;
            ViewBag.MinDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

            return View();
        }

        // ===== CẬP NHẬT POST: Bookings/Create - EMAIL + CHUYỂN KHOẢN + TIỆN ÍCH =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int fieldId, int timeSlotId, DateTime playDate, string? notes, 
            PaymentMethod paymentMethod = PaymentMethod.Cash, DepositType depositType = DepositType.None,
            int[]? amenityIds = null, int[]? amenityQuantities = null)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Lấy field info để hiển thị lại nếu có lỗi
            var field = await _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.TimeSlots)
                .FirstOrDefaultAsync(f => f.Id == fieldId);

            if (field == null)
            {
                TempData["Error"] = "Sân không tồn tại!";
                return RedirectToAction("Index", "FootballFields");
            }

            // Validate date
            if (playDate.Date < DateTime.Today.AddDays(1))
            {
                TempData["Error"] = "Ngày chơi phải từ ngày mai trở đi!";

                ViewData["Title"] = "Đặt sân - " + field.Name;
                ViewBag.Field = field;
                ViewBag.MinDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                return View();
            }


            // Validate time slot
            var timeSlot = await _context.TimeSlots.FindAsync(timeSlotId);
            if (playDate.Date == DateTime.Today)
            {
                var now = DateTime.Now.TimeOfDay;
                if (timeSlot.StartTime <= now)
                {
                    TempData["Error"] = "Khung giờ này đã qua! Vui lòng chọn khung giờ sau.";
                }
            }
            if (timeSlot == null)
            {
                TempData["Error"] = "Khung giờ không hợp lệ!";

                ViewData["Title"] = "Đặt sân - " + field.Name;
                ViewBag.Field = field;
                ViewBag.MinDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                return View();
            }

            // Check duplicate booking
            var existingBooking = await _context.Bookings
                .AnyAsync(b => b.FootballFieldId == fieldId &&
                              b.TimeSlotId == timeSlotId &&
                              b.PlayDate.Date == playDate.Date &&
                              b.Status != BookingStatus.Cancelled);

            if (existingBooking)
            {
                TempData["Error"] = "Khung giờ này đã được đặt! Vui lòng chọn khung giờ khác.";

                ViewData["Title"] = "Đặt sân - " + field.Name;
                ViewBag.Field = field;
                ViewBag.MinDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                return View();
            }

            // ✅ Tính tổng tiền tiện ích
            decimal amenitiesTotal = 0;
            var amenityItems = new List<BookingAmenity>();

            if (amenityIds != null && amenityQuantities != null && amenityIds.Length == amenityQuantities.Length)
            {
                for (int i = 0; i < amenityIds.Length; i++)
                {
                    if (amenityQuantities[i] <= 0) continue;

                    var amenity = await _context.Amenities.FindAsync(amenityIds[i]);
                    if (amenity != null && amenity.IsAvailable && amenity.FootballFieldId == fieldId)
                    {
                        var itemTotal = amenity.Price * amenityQuantities[i];
                        amenitiesTotal += itemTotal;
                        amenityItems.Add(new BookingAmenity
                        {
                            AmenityId = amenity.Id,
                            Quantity = amenityQuantities[i],
                            UnitPrice = amenity.Price,
                            TotalPrice = itemTotal
                        });
                    }
                }
            }

            // Create booking
            var booking = new Booking
            {
                UserId = userId!,
                FootballFieldId = fieldId,
                TimeSlotId = timeSlotId,
                PlayDate = playDate,
                BookingDate = DateTime.Now,
                TotalPrice = timeSlot.PricePerHour + amenitiesTotal,
                Status = BookingStatus.Pending,
                Notes = notes
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // ✅ Lưu tiện ích đã chọn
            if (amenityItems.Any())
            {
                foreach (var item in amenityItems)
                {
                    item.BookingId = booking.Id;
                }
                _context.BookingAmenities.AddRange(amenityItems);
                await _context.SaveChangesAsync();
            }

            // ✅ Nếu chọn chuyển khoản → tạo Payment record với thông tin đặt cọc
            if (paymentMethod == PaymentMethod.BankTransfer && depositType != DepositType.None)
            {
                decimal depositAmount = depositType == DepositType.Percent50 
                    ? booking.TotalPrice * 0.5m 
                    : booking.TotalPrice;

                var payment = new Payment
                {
                    BookingId = booking.Id,
                    Amount = booking.TotalPrice,
                    Method = PaymentMethod.BankTransfer,
                    DepositType = depositType,
                    DepositAmount = depositAmount,
                    IsPaid = false,
                    PaymentDate = DateTime.Now,
                    Notes = $"Chuyển khoản - Đặt cọc {(depositType == DepositType.Percent50 ? "50%" : "100%")}"
                };

                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();

                // Gửi email thông báo
                try
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user?.Email != null)
                    {
                        var timeSlotStr = $"{timeSlot.StartTime:hh\\:mm} - {timeSlot.EndTime:hh\\:mm}";
                        await _emailService.SendBookingConfirmationAsync(
                            toEmail: user.Email,
                            userName: user.UserName ?? "Khách hàng",
                            bookingId: booking.Id,
                            fieldName: field.Name,
                            playDate: playDate,
                            timeSlot: timeSlotStr,
                            totalPrice: booking.TotalPrice
                        );
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"❌ Failed to send confirmation email for booking #{booking.Id}");
                }

                TempData["Success"] = "Đặt sân thành công! Vui lòng chuyển khoản và upload biên lai.";
                return RedirectToAction("UploadReceipt", "Payment", new { bookingId = booking.Id });
            }

            // ✅ ===== THÊM PHẦN GỬI EMAIL (cho tiền mặt) =====
            try
            {
                // Lấy thông tin user
                var userCash = await _userManager.GetUserAsync(User);

                if (userCash?.Email != null)
                {
                    // Format time slot string
                    var timeSlotStr = $"{timeSlot.StartTime:hh\\:mm} - {timeSlot.EndTime:hh\\:mm}";

                    // Gửi email xác nhận
                    await _emailService.SendBookingConfirmationAsync(
                        toEmail: userCash.Email,
                        userName: userCash.UserName ?? "Khách hàng",
                        bookingId: booking.Id,
                        fieldName: field.Name,
                        playDate: playDate,
                        timeSlot: timeSlotStr,
                        totalPrice: booking.TotalPrice
                    );

                    _logger.LogInformation($"✅ Confirmation email sent to {userCash.Email} for booking #{booking.Id}");

                    TempData["Success"] = "Đặt sân thành công! Vui lòng kiểm tra email để xem chi tiết.";
                }
                else
                {
                    _logger.LogWarning($"⚠️ User email is null, cannot send confirmation for booking #{booking.Id}");
                    TempData["Success"] = "Đặt sân thành công! Vui lòng chờ xác nhận.";
                }
            }
            catch (Exception ex)
            {
                // Log error nhưng KHÔNG làm fail booking process
                _logger.LogError(ex, $"❌ Failed to send confirmation email for booking #{booking.Id}");

                // Vẫn hiện thông báo thành công vì booking đã được tạo
                TempData["Success"] = "Đặt sân thành công! Vui lòng chờ xác nhận.";
                TempData["Warning"] = "Không thể gửi email xác nhận. Vui lòng kiểm tra mục 'Lịch sử đặt sân'.";
            }

            return RedirectToAction("Details", new { id = booking.Id });
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.FootballField)
                    .ThenInclude(f => f.FieldType)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .Include(b => b.User)
                .Include(b => b.BookingAmenities)
                    .ThenInclude(ba => ba.Amenity)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (booking == null) return NotFound();

            ViewData["Title"] = "Chi tiết đặt sân #" + booking.Id;

            return View(booking);
        }

        // ✅ FIXED: POST: Bookings/Cancel - Add 24h policy check
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = await _context.Bookings
                .Include(b => b.FootballField)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null) return NotFound();

            // ✅ Check completed status
            if (booking.Status == BookingStatus.Completed)
            {
                TempData["Error"] = "Không thể hủy đơn đã hoàn thành!";
                return RedirectToAction("Details", new { id });
            }

            // ✅ CHECK 24h policy (SERVER-SIDE VALIDATION)
            if (booking.PlayDate.Date <= DateTime.Today.AddDays(1))
            {
                TempData["Error"] = "Không thể hủy đơn trong vòng 24h trước giờ chơi!";
                return RedirectToAction("Details", new { id });
            }

            // ✅ CHECK payment for refund warning
            if (booking.Payment != null && booking.Payment.IsPaid)
            {
                TempData["Warning"] = "Đơn này đã thanh toán. Vui lòng liên hệ để hoàn tiền.";
                booking.Notes = (booking.Notes ?? "") + "\n[YÊU CẦU HOÀN TIỀN]";
            }

            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();

            // ✅ Send cancellation email
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user?.Email != null)
                {
                    await _emailService.SendBookingCancellationAsync(
                        toEmail: user.Email,
                        userName: user.UserName ?? "Khách hàng",
                        bookingId: booking.Id
                    );

                    _logger.LogInformation($"✅ Cancellation email sent to {user.Email} for booking #{booking.Id}");

                    TempData["Success"] = "Đã hủy đơn đặt sân! Email thông báo đã được gửi.";
                }
                else
                {
                    TempData["Success"] = "Đã hủy đơn đặt sân!";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Failed to send cancellation email for booking #{booking.Id}");
                TempData["Success"] = "Đã hủy đơn đặt sân!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}