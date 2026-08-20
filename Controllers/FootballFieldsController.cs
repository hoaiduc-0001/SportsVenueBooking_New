using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace FootballFieldBooking_New.Controllers
{
    public class FootballFieldsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FootballFieldsController> _logger;

        public FootballFieldsController(ApplicationDbContext context, ILogger<FootballFieldsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ FIXED: GET: FootballFields - Add sort support
        public async Task<IActionResult> Index(string searchTerm = "", int? fieldTypeId = null, int? categoryId = null, string sortBy = "")
        {
            var query = _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.Category)
                .Include(f => f.TimeSlots)
                .Include(f => f.Reviews)  // ✅ For rating sort
                .Where(f => f.IsAvailable)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(f => f.Name.Contains(searchTerm) || 
                                        f.Location.Contains(searchTerm) ||
                                        (f.Description != null && f.Description.Contains(searchTerm)));
            }

            // Filter by type
            if (fieldTypeId.HasValue)
            {
                query = query.Where(f => f.FieldTypeId == fieldTypeId.Value);
            }

            // Filter by category
            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId.Value);
            }

            // ✅ SORT - Support from View
            var fields = sortBy switch
            {
                "name" => await query.OrderBy(f => f.Name).ToListAsync(),
                "price-asc" => await query.ToListAsync().ContinueWith(t => 
                    t.Result.OrderBy(f => f.TimeSlots.Any() ? f.TimeSlots.Min(ts => ts.PricePerHour) : 0).ToList()),
                "price-desc" => await query.ToListAsync().ContinueWith(t => 
                    t.Result.OrderByDescending(f => f.TimeSlots.Any() ? f.TimeSlots.Max(ts => ts.PricePerHour) : 0).ToList()),
                "rating" => await query.OrderByDescending(f => f.AverageRating).ToListAsync(),
                _ => await query.OrderBy(f => f.Name).ToListAsync()
            };

            ViewBag.FieldTypes = await _context.FieldTypes
                .Include(ft => ft.Category)
                .ToListAsync();
            ViewBag.Categories = await _context.FieldCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            // ✅ Set ViewData for maintaining filter state
            ViewData["CurrentSearch"] = searchTerm;
            ViewData["CurrentFieldType"] = fieldTypeId;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentSort"] = sortBy;

            return View(fields);
        }

        // ✅ AJAX: Lấy danh sách loại sân theo danh mục (môn thể thao)
        [HttpGet]
        public async Task<IActionResult> GetFieldTypesByCategory(int? categoryId)
        {
            var query = _context.FieldTypes.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(ft => ft.CategoryId == categoryId.Value);
            }

            var fieldTypes = await query
                .Select(ft => new
                {
                    ft.Id,
                    ft.Name,
                    ft.PlayerCount,
                    ft.CategoryId
                })
                .OrderBy(ft => ft.Name)
                .ToListAsync();

            return Json(fieldTypes);
        }

        // ===== FIX: Details Method - Load đầy đủ dữ liệu cho Reviews =====
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                TempData["Error"] = "Không tìm thấy sân!";
                return RedirectToAction(nameof(Index));
            }

            // ✅ LOAD ĐẦY ĐỦ DỮ LIỆU CHO REVIEWS
            var field = await _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.Category)
                .Include(f => f.TimeSlots)
                .Include(f => f.Reviews)                    // ← Load Reviews
                    .ThenInclude(r => r.User)               // ← Load User của Review
                .Include(f => f.Bookings)                   // ← Load Bookings để check completed
                    .ThenInclude(b => b.User)               // ← Load User của Booking
                .FirstOrDefaultAsync(m => m.Id == id);

            if (field == null)
            {
                TempData["Error"] = "Sân không tồn tại!";
                return RedirectToAction(nameof(Index));
            }

            // ViewData cho breadcrumb
            ViewData["Title"] = field.Name;
            ViewData["Breadcrumb"] = "Danh sách sân / " + field.Name;

            // ViewBag cho related info
            ViewBag.MinPrice = field.TimeSlots.Any() ? field.TimeSlots.Min(ts => ts.PricePerHour) : 0;
            ViewBag.MaxPrice = field.TimeSlots.Any() ? field.TimeSlots.Max(ts => ts.PricePerHour) : 0;
            ViewBag.TotalSlots = field.TimeSlots.Count;

            // ✅ DEBUG: Log để kiểm tra dữ liệu
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(userId))
            {
                var completedBookings = field.Bookings
                    .Where(b => b.UserId == userId && b.Status == BookingStatus.Completed)
                    .ToList();

                var userReview = field.Reviews.FirstOrDefault(r => r.UserId == userId);

                _logger.LogInformation("=== REVIEW DEBUG INFO ===");
                _logger.LogInformation($"Field ID: {id}");
                _logger.LogInformation($"User ID: {userId}");
                _logger.LogInformation($"Total Bookings for this field: {field.Bookings.Count(b => b.UserId == userId)}");
                _logger.LogInformation($"Completed Bookings: {completedBookings.Count}");
                _logger.LogInformation($"User has Review: {userReview != null}");
                _logger.LogInformation($"Total Reviews: {field.Reviews.Count}");
                _logger.LogInformation($"Average Rating: {field.AverageRating}");

                if (completedBookings.Any())
                {
                    foreach (var booking in completedBookings)
                    {
                        _logger.LogInformation($"  - Booking ID: {booking.Id}, PlayDate: {booking.PlayDate}, Status: {booking.Status}");
                    }
                }
                else
                {
                    _logger.LogWarning("User has NO completed bookings for this field!");
                }

                _logger.LogInformation("========================");
            }
            else
            {
                _logger.LogInformation("User is not authenticated");
            }

            return View(field);
        }

        // GET: FootballFields/GetAvailableSlots
        // Minh họa: JsonResult, AJAX endpoint
        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(int fieldId, DateTime date)
        {
            var fieldExists = await _context.FootballFields.AnyAsync(f => f.Id == fieldId);
            if (!fieldExists)
            {
                return NotFound(new { error = "Sân không tồn tại!" });
            }

            // Validate date
            if (date.Date < DateTime.Today)
            {
                return BadRequest(new { error = "Ngày không hợp lệ!" });
            }
            var slots = await _context.TimeSlots
                .Where(ts => ts.FootballFieldId == fieldId)
                .Select(ts => new
                {
                    ts.Id,
                    StartTime = ts.StartTime.ToString(@"hh\:mm"),
                    EndTime = ts.EndTime.ToString(@"hh\:mm"),
                    ts.PricePerHour,
                    ts.IsWeekend,
                    IsBooked = _context.Bookings.Any(b =>
                        b.TimeSlotId == ts.Id &&
                        b.PlayDate.Date == date.Date &&
                        b.Status != BookingStatus.Cancelled)
                })
                .ToListAsync();

            return Json(slots);
        }

        // GET: FootballFields/GetAmenities?fieldId=1
        // AJAX endpoint: Lấy danh sách tiện ích theo sân
        [HttpGet]
        public async Task<IActionResult> GetAmenities(int fieldId)
        {
            var amenities = await _context.Amenities
                .Where(a => a.FootballFieldId == fieldId && a.IsAvailable)
                .OrderBy(a => a.Category)
                .ThenBy(a => a.Name)
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.Description,
                    a.Price,
                    Category = a.Category.ToString(),
                    a.IconClass
                })
                .ToListAsync();

            return Json(amenities);
        }
    }
}