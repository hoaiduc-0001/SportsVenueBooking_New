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
    public class AmenitiesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AmenitiesController> _logger;

        public AmenitiesController(ApplicationDbContext context, ILogger<AmenitiesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index(int? fieldId, AmenityCategory? category)
        {
            var query = _context.Amenities.Include(a => a.FootballField).AsQueryable();

            if (fieldId.HasValue)
            {
                query = query.Where(a => a.FootballFieldId == fieldId.Value);
                ViewBag.SelectedFieldId = fieldId;
            }

            if (category.HasValue)
            {
                query = query.Where(a => a.Category == category.Value);
                ViewBag.SelectedCategory = category;
            }

            var amenities = await query.OrderBy(a => a.FootballField.Name).ThenBy(a => a.Category).ThenBy(a => a.Name).ToListAsync();

            ViewBag.TotalCount = await _context.Amenities.CountAsync();
            ViewBag.EquipmentCount = await _context.Amenities.CountAsync(a => a.Category == AmenityCategory.Equipment);
            ViewBag.DrinkCount = await _context.Amenities.CountAsync(a => a.Category == AmenityCategory.Drink);
            ViewBag.SnackCount = await _context.Amenities.CountAsync(a => a.Category == AmenityCategory.Snack);

            PopulateDropdowns(fieldId);

            return View(amenities);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View("CreateEdit", new Amenity { IsAvailable = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Amenity amenity)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(amenity);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Thêm tiện ích thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating amenity");
                    TempData["Error"] = "Có lỗi xảy ra khi thêm tiện ích.";
                }
            }
            PopulateDropdowns(amenity.FootballFieldId);
            return View("CreateEdit", amenity);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var amenity = await _context.Amenities.FindAsync(id);
            if (amenity == null)
            {
                return NotFound();
            }

            PopulateDropdowns(amenity.FootballFieldId);
            return View("CreateEdit", amenity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Amenity amenity)
        {
            if (id != amenity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(amenity);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật tiện ích thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!AmenityExists(amenity.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        _logger.LogError(ex, "Concurrency error editing amenity");
                        TempData["Error"] = "Có lỗi xảy ra khi cập nhật tiện ích.";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error editing amenity");
                    TempData["Error"] = "Có lỗi xảy ra khi cập nhật tiện ích.";
                }
            }
            PopulateDropdowns(amenity.FootballFieldId);
            return View("CreateEdit", amenity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var amenity = await _context.Amenities.FindAsync(id);
            if (amenity != null)
            {
                try
                {
                    _context.Amenities.Remove(amenity);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Xóa tiện ích thành công!";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting amenity");
                    TempData["Error"] = "Có lỗi xảy ra, không thể xóa tiện ích lúc này.";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy tiện ích.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailability(int id)
        {
            var amenity = await _context.Amenities.FindAsync(id);
            if (amenity != null)
            {
                try
                {
                    amenity.IsAvailable = !amenity.IsAvailable;
                    _context.Update(amenity);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Đã {(amenity.IsAvailable ? "bật" : "tắt")} trạng thái còn hàng của tiện ích.";
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error toggling amenity availability");
                    TempData["Error"] = "Có lỗi xảy ra khi thay đổi trạng thái.";
                }
            }
            else
            {
                TempData["Error"] = "Không tìm thấy tiện ích.";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool AmenityExists(int id)
        {
            return _context.Amenities.Any(e => e.Id == id);
        }

        private void PopulateDropdowns(int? selectedField = null)
        {
            ViewBag.Fields = new SelectList(_context.FootballFields.OrderBy(f => f.Name), "Id", "Name", selectedField);
            
            var categories = Enum.GetValues(typeof(AmenityCategory))
                .Cast<AmenityCategory>()
                .Select(c => new SelectListItem
                {
                    Value = ((int)c).ToString(),
                    Text = GetCategoryDisplayName(c)
                });
            ViewBag.Categories = new SelectList(categories, "Value", "Text");
        }

        private string GetCategoryDisplayName(AmenityCategory category)
        {
            return category switch
            {
                AmenityCategory.Equipment => "Dụng cụ thể thao",
                AmenityCategory.Drink => "Nước uống",
                AmenityCategory.Snack => "Đồ ăn nhẹ",
                _ => category.ToString()
            };
        }
    }
}
