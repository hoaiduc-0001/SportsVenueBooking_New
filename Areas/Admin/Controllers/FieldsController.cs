using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FootballFieldBooking_New.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FieldsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FieldsController> _logger;

        public FieldsController(ApplicationDbContext context, ILogger<FieldsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Fields
        public async Task<IActionResult> Index(string searchTerm, int? fieldTypeId, int? categoryId, bool? isAvailable)
        {
            ViewData["Title"] = "Quản lý sân bóng";
            ViewData["CurrentSearch"] = searchTerm;
            ViewData["CurrentFieldType"] = fieldTypeId;
            ViewData["CurrentCategory"] = categoryId;
            ViewData["CurrentAvailable"] = isAvailable;

            ViewBag.FieldTypes = await _context.FieldTypes.ToListAsync();
            ViewBag.Categories = await _context.FieldCategories.OrderBy(c => c.SortOrder).ToListAsync();

            var query = _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.Category)
                .Include(f => f.TimeSlots)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(f => f.Name.Contains(searchTerm) ||
                                        f.Location.Contains(searchTerm));
            }

            // Filter by field type
            if (fieldTypeId.HasValue)
            {
                query = query.Where(f => f.FieldTypeId == fieldTypeId.Value);
            }

            // Filter by category
            if (categoryId.HasValue)
            {
                query = query.Where(f => f.CategoryId == categoryId.Value);
            }

            // Filter by availability
            if (isAvailable.HasValue)
            {
                query = query.Where(f => f.IsAvailable == isAvailable.Value);
            }

            var fields = await query.OrderBy(f => f.Name).ToListAsync();

            return View(fields);
        }

        // GET: Admin/Fields/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var field = await _context.FootballFields
                .Include(f => f.FieldType)
                .Include(f => f.Category)
                .Include(f => f.TimeSlots)
                .Include(f => f.Bookings)
                    .ThenInclude(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (field == null) return NotFound();

            ViewData["Title"] = "Chi tiết sân - " + field.Name;

            // Statistics
            ViewBag.TotalBookings = field.Bookings.Count;
            ViewBag.CompletedBookings = field.Bookings.Count(b => b.Status == BookingStatus.Completed);
            ViewBag.Revenue = field.Bookings
                .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                .Sum(b => (decimal?)b.TotalPrice) ?? 0;

            return View(field);
        }

        // GET: Admin/Fields/Create
        public async Task<IActionResult> Create()
        {
            await PopulateFieldFormDropdowns();
            ViewData["Title"] = "Thêm sân mới";
            return View();
        }

        // POST: Admin/Fields/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,FieldTypeId,CategoryId,Location,Description,ImageUrl,IsAvailable")] FootballField field, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Handle image upload
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        // Validate file size (5MB max)
                        if (ImageFile.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError("ImageFile", "Kích thước file không được vượt quá 5MB");
                            await PopulateFieldFormDropdowns(field);
                            return View(field);
                        }

                        // Validate file extension
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(ImageFile.FileName).ToLower();
                        if (!allowedExtensions.Contains(extension))
                        {
                            ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh: JPG, PNG, GIF");
                            await PopulateFieldFormDropdowns(field);
                            return View(field);
                        }

                        // Create uploads directory if not exists
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "fields");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        // Generate unique filename
                        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(ImageFile.FileName)}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        // Save file
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageFile.CopyToAsync(fileStream);
                        }

                        // Set ImageUrl
                        field.ImageUrl = $"/images/fields/{uniqueFileName}";
                    }
                    else if (string.IsNullOrEmpty(field.ImageUrl))
                    {
                        // Set default image if no image provided
                        field.ImageUrl = "/images/default-field.jpg";
                    }

                    _context.Add(field);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Đã tạo sân {field.Name} thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating field");
                    ModelState.AddModelError("", "Có lỗi khi tạo sân: " + ex.Message);
                }
            }
            else
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning($"Validation error: {error.ErrorMessage}");
                }
            }

            await PopulateFieldFormDropdowns(field);
            ViewData["Title"] = "Thêm sân mới";
            return View(field);
        }

        // GET: Admin/Fields/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var field = await _context.FootballFields.FindAsync(id);
            if (field == null) return NotFound();

            ViewData["Title"] = "Chỉnh sửa sân - " + field.Name;
            await PopulateFieldFormDropdowns(field);
            
            // Load stats for display
            var bookingCount = await _context.Bookings.CountAsync(b => b.FootballFieldId == id);
            var avgRating = await _context.Reviews
                .Where(r => r.FootballFieldId == id)
                .AverageAsync(r => (decimal?)r.Rating) ?? 0;
            var totalRevenue = await _context.Bookings
                .Where(b => b.FootballFieldId == id && b.Status == BookingStatus.Confirmed)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
            
            ViewBag.TotalBookings = bookingCount;
            ViewBag.AverageRating = Math.Round(avgRating, 1);
            ViewBag.TotalRevenue = Math.Round(totalRevenue / 1000, 0); // Convert to thousands
            
            return View(field);
        }

        // POST: Admin/Fields/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,FieldTypeId,CategoryId,Location,Description,ImageUrl,IsAvailable")] FootballField field, IFormFile ImageFile)
        {
            if (id != field.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingField = await _context.FootballFields.FindAsync(id);
                    if (existingField == null)
                    {
                        return NotFound();
                    }

                    // Store old image path for potential deletion
                    var oldImagePath = existingField.ImageUrl;

                    // Handle image upload
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        // Validate file size (5MB max)
                        if (ImageFile.Length > 5 * 1024 * 1024)
                        {
                            ModelState.AddModelError("ImageFile", "Kích thước file không được vượt quá 5MB");
                            await PopulateFieldFormDropdowns(field);
                            
                            // Load stats for view
                            var bookingCount = await _context.Bookings.CountAsync(b => b.FootballFieldId == id);
                            var avgRating = await _context.Reviews
                                .Where(r => r.FootballFieldId == id)
                                .AverageAsync(r => (decimal?)r.Rating) ?? 0;
                            var totalRevenue = await _context.Bookings
                                .Where(b => b.FootballFieldId == id && b.Status == BookingStatus.Confirmed)
                                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
                            
                            ViewBag.TotalBookings = bookingCount;
                            ViewBag.AverageRating = Math.Round(avgRating, 1);
                            ViewBag.TotalRevenue = Math.Round(totalRevenue / 1000, 0);
                            
                            return View(field);
                        }

                        // Validate file extension
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(ImageFile.FileName).ToLower();
                        if (!allowedExtensions.Contains(extension))
                        {
                            ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh: JPG, PNG, GIF");
                            await PopulateFieldFormDropdowns(field);
                            return View(field);
                        }

                        // Create uploads directory if not exists
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "fields");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        // Generate unique filename
                        var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(ImageFile.FileName)}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        // Save file
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await ImageFile.CopyToAsync(fileStream);
                        }

                        // Update ImageUrl
                        field.ImageUrl = $"/images/fields/{uniqueFileName}";

                        // Delete old image if exists and is not default
                        if (!string.IsNullOrEmpty(oldImagePath) && 
                            oldImagePath != "/images/default-field.jpg" &&
                            oldImagePath.StartsWith("/images/fields/"))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }
                    }
                    else if (string.IsNullOrEmpty(field.ImageUrl))
                    {
                        // Keep old image if no new image provided
                        field.ImageUrl = oldImagePath;
                    }

                    // Update fields
                    existingField.Name = field.Name;
                    existingField.FieldTypeId = field.FieldTypeId;
                    existingField.CategoryId = field.CategoryId;
                    existingField.Location = field.Location;
                    existingField.Description = field.Description;
                    existingField.ImageUrl = field.ImageUrl;
                    existingField.IsAvailable = field.IsAvailable;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Đã cập nhật sân {field.Name} thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.FootballFields.AnyAsync(e => e.Id == field.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating field");
                    ModelState.AddModelError("", "Có lỗi khi cập nhật: " + ex.Message);
                }
            }
            else
            {
                // Log validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogWarning($"Validation error: {error.ErrorMessage}");
                }
            }

            ViewData["Title"] = "Chỉnh sửa sân - " + field.Name;
            await PopulateFieldFormDropdowns(field);
            
            // Load stats for view
            var bookings = await _context.Bookings.CountAsync(b => b.FootballFieldId == id);
            var rating = await _context.Reviews
                .Where(r => r.FootballFieldId == id)
                .AverageAsync(r => (decimal?)r.Rating) ?? 0;
            var revenue = await _context.Bookings
                .Where(b => b.FootballFieldId == id && b.Status == BookingStatus.Confirmed)
                .SumAsync(b => (decimal?)b.TotalPrice) ?? 0;
            
            ViewBag.TotalBookings = bookings;
            ViewBag.AverageRating = Math.Round(rating, 1);
            ViewBag.TotalRevenue = Math.Round(revenue / 1000, 0);
            
            return View(field);
        }

        // POST: Admin/Fields/ToggleAvailability/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var field = await _context.FootballFields.FindAsync(id);
            if (field == null) return NotFound();

            field.IsAvailable = !field.IsAvailable;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã {(field.IsAvailable ? "kích hoạt" : "tạm ngưng")} sân {field.Name}!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Fields/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var field = await _context.FootballFields
                .Include(f => f.FieldType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (field == null) return NotFound();

            ViewData["Title"] = "Xóa sân - " + field.Name;
            return View(field);
        }

        // POST: Admin/Fields/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var field = await _context.FootballFields
                .Include(f => f.TimeSlots)
                .Include(f => f.Reviews)
                .FirstOrDefaultAsync(f => f.Id == id);
                
            if (field != null)
            {
                // Check if has bookings
                var hasBookings = await _context.Bookings.AnyAsync(b => b.FootballFieldId == id);
                if (hasBookings)
                {
                    TempData["Error"] = "Không thể xóa sân đã có lịch đặt. Hãy tạm ngưng sân thay vì xóa.";
                    return RedirectToAction(nameof(Index));
                }

                // ✅ Kiểm tra TimeSlots
                if (field.TimeSlots != null && field.TimeSlots.Any())
                {
                    TempData["Error"] = "Không thể xóa sân đang có khung giờ. Hãy xóa các khung giờ trước.";
                    return RedirectToAction(nameof(Index));
                }

                // ✅ Kiểm tra Reviews
                if (field.Reviews != null && field.Reviews.Any())
                {
                    TempData["Error"] = "Không thể xóa sân đã có đánh giá. Hãy tạm ngưng sân thay vì xóa.";
                    return RedirectToAction(nameof(Index));
                }

                _context.FootballFields.Remove(field);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Đã xóa sân {field.Name}!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool FieldExists(int id)
        {
            return _context.FootballFields.Any(e => e.Id == id);
        }

        private async Task PopulateFieldFormDropdowns(FootballField? field = null)
        {
            ViewData["FieldTypeId"] = new SelectList(
                await _context.FieldTypes.ToListAsync(), "Id", "Name", field?.FieldTypeId);
            ViewData["CategoryId"] = new SelectList(
                await _context.FieldCategories
                    .Where(c => c.IsActive || (field != null && c.Id == field.CategoryId))
                    .OrderBy(c => c.SortOrder)
                    .ToListAsync(),
                "Id", "Name", field?.CategoryId);
        }
    }
}