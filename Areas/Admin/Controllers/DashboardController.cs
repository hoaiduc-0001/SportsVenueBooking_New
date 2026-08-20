using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballFieldBooking_New.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            ILogger<DashboardController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<IActionResult> Index(string period = "month", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                ViewData["Title"] = "Dashboard";

                // ===== TÍNH TOÁN KHOẢNG THỜI GIAN LỌC =====
                var now = DateTime.Now;
                DateTime start;
                DateTime end;

                switch (period?.ToLower())
                {
                    case "today":
                        start = now.Date;
                        end = now.Date.AddDays(1).AddTicks(-1);
                        break;
                    case "7days":
                        start = now.Date.AddDays(-6);
                        end = now.Date.AddDays(1).AddTicks(-1);
                        break;
                    case "month":
                        start = new DateTime(now.Year, now.Month, 1);
                        end = start.AddMonths(1).AddTicks(-1);
                        break;
                    case "lastmonth":
                        start = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                        end = new DateTime(now.Year, now.Month, 1).AddTicks(-1);
                        break;
                    case "year":
                        start = new DateTime(now.Year, 1, 1);
                        end = new DateTime(now.Year, 12, 31, 23, 59, 59);
                        break;
                    case "custom":
                        start = fromDate ?? now.Date.AddDays(-30);
                        end = toDate.HasValue ? toDate.Value.Date.AddDays(1).AddTicks(-1) : now;
                        break;
                    default:
                        period = "month";
                        start = new DateTime(now.Year, now.Month, 1);
                        end = start.AddMonths(1).AddTicks(-1);
                        break;
                }

                ViewData["CurrentPeriod"] = period;
                ViewData["FromDate"] = start.ToString("yyyy-MM-dd");
                ViewData["ToDate"] = end.ToString("yyyy-MM-dd");
                ViewData["PeriodDisplay"] = period switch
                {
                    "today" => $"Hôm nay ({start:dd/MM/yyyy})",
                    "7days" => $"7 ngày qua ({start:dd/MM/yyyy} - {end:dd/MM/yyyy})",
                    "month" => $"Tháng này (Tháng {start.Month}/{start.Year})",
                    "lastmonth" => $"Tháng trước (Tháng {start.Month}/{start.Year})",
                    "year" => $"Năm {start.Year}",
                    "custom" => $"Từ {start:dd/MM/yyyy} đến {end:dd/MM/yyyy}",
                    _ => $"Tháng này"
                };

                // ===== BOOKING STATISTICS TRONG KHOẢNG THỜI GIAN =====
                var totalFields = await _context.FootballFields.CountAsync();
                
                var bookingsInPeriodQuery = _context.Bookings
                    .Where(b => b.BookingDate >= start && b.BookingDate <= end);

                var totalBookings = await bookingsInPeriodQuery.CountAsync();
                var todayBookings = await _context.Bookings
                    .Where(b => b.PlayDate.Date == DateTime.Today)
                    .CountAsync();
                var pendingBookings = await bookingsInPeriodQuery
                    .Where(b => b.Status == BookingStatus.Pending)
                    .CountAsync();
                var totalRevenue = await bookingsInPeriodQuery
                    .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                    .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
                var todayRevenue = await _context.Bookings
                    .Where(b => b.PlayDate.Date == DateTime.Today &&
                               (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed))
                    .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;

                // Tạo stats object
                var stats = new
                {
                    TotalFields = totalFields,
                    TotalBookings = totalBookings,
                    TodayBookings = todayBookings,
                    PendingBookings = pendingBookings,
                    TotalRevenue = totalRevenue,
                    TodayRevenue = todayRevenue
                };
                ViewBag.Stats = stats;

                // ===== USER STATISTICS =====
                var allUsers = await _userManager.Users.ToListAsync();

                // Total users
                ViewBag.TotalUsers = allUsers.Count;

                // Load profiles
                var userIds = allUsers.Select(u => u.Id).ToList();
                var profiles = await _context.UserProfiles
                    .Where(p => userIds.Contains(p.UserId))
                    .ToListAsync();

                // New users in selected period
                var newUsersCount = profiles.Count(p => p.CreatedDate >= start && p.CreatedDate <= end);
                ViewBag.NewUsersCount = newUsersCount;

                var adminCount = 0;
                var customerCount = 0;
                var lockedCount = allUsers.Count(u => u.LockoutEnd != null && u.LockoutEnd > DateTimeOffset.Now);

                foreach (var user in allUsers)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    if (roles.Contains("Admin")) adminCount++;
                    else if (roles.Contains("Customer")) customerCount++;
                }

                ViewBag.AdminCount = adminCount;
                ViewBag.CustomerCount = customerCount;
                ViewBag.LockedUsersCount = lockedCount;

                // ===== RECENT BOOKINGS TRONG KHOẢNG THỜI GIAN =====
                var recentBookings = await bookingsInPeriodQuery
                    .Include(b => b.User)
                    .Include(b => b.FootballField)
                        .ThenInclude(f => f.FieldType)
                    .Include(b => b.TimeSlot)
                    .OrderByDescending(b => b.BookingDate)
                    .Take(10)
                    .ToListAsync();
                ViewBag.RecentBookings = recentBookings ?? new List<Booking>();

                // ===== POPULAR FIELDS TRONG KHOẢNG THỜI GIAN =====
                var popularFields = await bookingsInPeriodQuery
                    .Include(b => b.FootballField)
                        .ThenInclude(f => f.FieldType)
                    .GroupBy(b => b.FootballField)
                    .Select(g => new
                    {
                        Field = g.Key,
                        BookingCount = g.Count()
                    })
                    .OrderByDescending(x => x.BookingCount)
                    .Take(5)
                    .ToListAsync();
                ViewBag.PopularFields = popularFields;

                _logger.LogInformation("Dashboard loaded successfully");
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                TempData["Error"] = "Có lỗi khi tải dashboard. Vui lòng thử lại!";

                // Set default values để tránh crash
                ViewBag.Stats = new
                {
                    TotalFields = 0,
                    TotalBookings = 0,
                    TodayBookings = 0,
                    PendingBookings = 0,
                    TotalRevenue = 0m,
                    TodayRevenue = 0m
                };
                ViewBag.TotalUsers = 0;
                ViewBag.NewUsersCount = 0;
                ViewBag.AdminCount = 0;
                ViewBag.CustomerCount = 0;
                ViewBag.LockedUsersCount = 0;
                ViewBag.RecentBookings = new List<Booking>();
                ViewBag.PopularFields = new List<object>();

                return View();
            }
        }
    }
}