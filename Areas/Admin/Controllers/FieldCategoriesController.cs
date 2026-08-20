using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FootballFieldBooking_New.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class FieldCategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FieldCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Quản lý danh mục sân";
            var categories = await _context.FieldCategories
                .Include(c => c.FootballFields)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            ViewData["Title"] = "Thêm danh mục mới";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,SortOrder,IsActive")] FieldCategory category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã tạo danh mục {category.Name} thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["Title"] = "Thêm danh mục mới";
            return View(category);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.FieldCategories.FindAsync(id);
            if (category == null) return NotFound();

            ViewData["Title"] = "Chỉnh sửa danh mục - " + category.Name;
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,SortOrder,IsActive")] FieldCategory category)
        {
            if (id != category.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Đã cập nhật danh mục {category.Name} thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.FieldCategories.AnyAsync(e => e.Id == category.Id))
                        return NotFound();
                    throw;
                }
            }

            ViewData["Title"] = "Chỉnh sửa danh mục - " + category.Name;
            return View(category);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var category = await _context.FieldCategories
                .Include(c => c.FootballFields)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return NotFound();

            ViewData["Title"] = "Xóa danh mục - " + category.Name;
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.FieldCategories
                .Include(c => c.FootballFields)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) return NotFound();

            if (category.FootballFields.Any())
            {
                TempData["Error"] = "Không thể xóa danh mục đang có sân. Hãy chuyển sân sang danh mục khác trước.";
                return RedirectToAction(nameof(Index));
            }

            _context.FieldCategories.Remove(category);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa danh mục {category.Name}!";
            return RedirectToAction(nameof(Index));
        }
    }
}
