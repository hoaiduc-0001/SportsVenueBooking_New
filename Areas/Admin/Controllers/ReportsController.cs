using FootballFieldBooking_New.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballFieldBooking_New.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string period = "month", DateTime? fromDate = null, DateTime? toDate = null)
        {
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

            // Tổng doanh thu trong khoảng chọn
            var periodRevenue = await _context.Payments
                .Where(p => p.IsPaid && p.PaymentDate >= start && p.PaymentDate <= end)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Tổng doanh thu toàn thời gian
            var totalRevenue = await _context.Payments
                .Where(p => p.IsPaid)
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            // Tổng số lượt đặt trong khoảng chọn
            var periodBookings = await _context.Bookings
                .CountAsync(b => b.BookingDate >= start && b.BookingDate <= end);

            // Số lượt đặt chờ xác nhận
            var pendingBookings = await _context.Bookings
                .CountAsync(b => b.BookingDate >= start && b.BookingDate <= end && b.Status == Models.BookingStatus.Pending);

            // Số khách hàng mới trong khoảng chọn
            var newCustomers = await _context.UserProfiles
                .CountAsync(u => u.CreatedDate >= start && u.CreatedDate <= end);

            // Sân được đặt nhiều nhất trong khoảng chọn
            var topField = await _context.Bookings
                .Where(b => b.BookingDate >= start && b.BookingDate <= end)
                .Include(b => b.FootballField)
                .GroupBy(b => b.FootballField.Name)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefaultAsync() ?? "Chưa có dữ liệu";

            // Dữ liệu biểu đồ 12 tháng năm nay
            var startOfYear = new DateTime(now.Year, 1, 1);
            var allPayments = await _context.Payments
                .Where(p => p.IsPaid && p.PaymentDate >= startOfYear)
                .Select(p => new { p.PaymentDate, p.Amount })
                .ToListAsync();

            var monthRevenue = new List<decimal>();
            for (int m = 1; m <= 12; m++)
            {
                var revenue = allPayments
                    .Where(p => p.PaymentDate.Month == m)
                    .Sum(p => p.Amount);
                monthRevenue.Add(revenue);
            }

            // Tỷ lệ đặt sân theo loại sân trong khoảng chọn
            var fieldTypeStats = await _context.Bookings
                .Where(b => b.BookingDate >= start && b.BookingDate <= end)
                .Include(b => b.FootballField)
                    .ThenInclude(f => f.FieldType)
                .GroupBy(b => b.FootballField.FieldType.Name)
                .Select(g => new
                {
                    Type = g.Key,
                    Total = g.Count()
                })
                .ToListAsync();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.MonthlyRevenue = periodRevenue;
            ViewBag.TotalBookings = periodBookings;
            ViewBag.PendingBookings = pendingBookings;
            ViewBag.NewCustomers = newCustomers;
            ViewBag.TopField = topField;

            ViewBag.MonthLabels = Enumerable.Range(1, 12).Select(m => $"Tháng {m}").ToList();
            ViewBag.MonthRevenue = monthRevenue;
            ViewBag.FieldTypeLabels = fieldTypeStats.Select(x => x.Type).ToList();
            ViewBag.FieldTypeCounts = fieldTypeStats.Select(x => x.Total).ToList();

            return View();
        }
    }
}
