using FootballFieldBooking_New.Data;
using FootballFieldBooking_New.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace FootballFieldBooking_New.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<ProfileController> _logger;

        public ProfileController(
            ApplicationDbContext context, 
            UserManager<IdentityUser> userManager,
            ILogger<ProfileController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: Profile
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            var bookings = await _context.Bookings
                .Include(b => b.FootballField)
                .Include(b => b.TimeSlot)
                .Include(b => b.Payment)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .Take(5)
                .ToListAsync();

            var viewModel = new UserProfileViewModel
            {
                User = user,
                Profile = profile,
                RecentBookings = bookings,
                TotalBookings = await _context.Bookings.CountAsync(b => b.UserId == userId),
                TotalSpent = await _context.Bookings
                    .Where(b => b.UserId == userId && b.Status == BookingStatus.Completed)
                    .SumAsync(b => b.TotalPrice)
            };

            return View(viewModel);
        }

        // GET: Profile/Edit
        public async Task<IActionResult> Edit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null)
                return NotFound();

            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

            var viewModel = new EditProfileViewModel
            {
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                FullName = profile?.FullName ?? "",
                HouseNumber = "", // Will be filled by user
                Street = "", // Will be filled by user
                Province = profile?.Province ?? "",
                District = profile?.District ?? "",
                Ward = profile?.Ward ?? "",
                DateOfBirth = profile?.DateOfBirth,
                Gender = profile?.Gender ?? "",
                CurrentAvatarUrl = profile?.AvatarUrl
            };

            return View(viewModel);
        }

        // POST: Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model, IFormFile? AvatarFile)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var user = await _userManager.FindByIdAsync(userId!);

                    if (user == null)
                        return NotFound();

                    // FORCE email from current user (KHÔNG CHO ĐỔI)
                    model.Email = user.Email!;

                    // Update phone if changed
                    if (user.PhoneNumber != model.PhoneNumber)
                    {
                        user.PhoneNumber = model.PhoneNumber;
                        await _userManager.UpdateAsync(user);
                    }

                    // Update or create profile
                    var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

                    if (profile == null)
                    {
                        profile = new UserProfile 
                        { 
                            UserId = userId!,
                            CreatedDate = DateTime.Now
                        };
                        _context.UserProfiles.Add(profile);
                    }

                    // Handle avatar upload
                    if (AvatarFile != null && AvatarFile.Length > 0)
                    {
                        // Validate file size (2MB max)
                        if (AvatarFile.Length > 2 * 1024 * 1024)
                        {
                            ModelState.AddModelError("AvatarFile", "Kích thước file không được vượt quá 2MB");
                            return View(model);
                        }

                        // Validate file extension
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                        var extension = Path.GetExtension(AvatarFile.FileName).ToLower();
                        if (!allowedExtensions.Contains(extension))
                        {
                            ModelState.AddModelError("AvatarFile", "Chỉ chấp nhận file ảnh: JPG, PNG, GIF");
                            return View(model);
                        }

                        // Create uploads directory if not exists
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars");
                        if (!Directory.Exists(uploadsFolder))
                        {
                            Directory.CreateDirectory(uploadsFolder);
                        }

                        // Delete old avatar if exists
                        if (!string.IsNullOrEmpty(profile.AvatarUrl) && 
                            profile.AvatarUrl.StartsWith("/images/avatars/"))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", profile.AvatarUrl.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Generate unique filename
                        var uniqueFileName = $"{userId}_{Guid.NewGuid()}{extension}";
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        // Save file
                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await AvatarFile.CopyToAsync(fileStream);
                        }

                        // ✅ FIX: Correct path with 's'
                        profile.AvatarUrl = $"/images/avatars/{uniqueFileName}";
                        
                        _logger.LogInformation($"✅ Avatar saved: {profile.AvatarUrl}");
                    }

                    // Update profile info
                    profile.FullName = model.FullName;
                    
                    // ✅ Build full address from components
                    var addressParts = new List<string>();
                    if (!string.IsNullOrEmpty(model.HouseNumber))
                        addressParts.Add(model.HouseNumber);
                    if (!string.IsNullOrEmpty(model.Street))
                        addressParts.Add(model.Street);
                    if (!string.IsNullOrEmpty(model.Ward))
                        addressParts.Add(model.Ward);
                    if (!string.IsNullOrEmpty(model.District))
                        addressParts.Add(model.District);
                    if (!string.IsNullOrEmpty(model.Province))
                        addressParts.Add(model.Province);
                    
                    profile.Address = string.Join(", ", addressParts);
                    profile.Province = model.Province;
                    profile.District = model.District;
                    profile.Ward = model.Ward;
                    
                    profile.DateOfBirth = model.DateOfBirth;
                    profile.Gender = model.Gender;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating profile");
                    ModelState.AddModelError("", "Có lỗi khi cập nhật thông tin: " + ex.Message);
                }
            }

            return View(model);
        }
    }

    // View Models
    public class UserProfileViewModel
    {
        public IdentityUser User { get; set; } = null!;
        public UserProfile? Profile { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
        public int TotalBookings { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class EditProfileViewModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Phone]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Họ tên phải từ 3-100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = "";

        [Display(Name = "Số nhà")]
        public string HouseNumber { get; set; } = "";

        [Display(Name = "Đường")]
        public string Street { get; set; } = "";

        [Display(Name = "Tỉnh/Thành phố")]
        public string Province { get; set; } = "";

        [Display(Name = "Quận/Huyện")]
        public string District { get; set; } = "";

        [Display(Name = "Phường/Xã")]
        public string Ward { get; set; } = "";

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Giới tính")]
        public string Gender { get; set; } = "";

        public string? CurrentAvatarUrl { get; set; }
    }
}