using System.ComponentModel.DataAnnotations;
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
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context,
            ILogger<UsersController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        // GET: Admin/Users
        public async Task<IActionResult> Index(string searchTerm = "", string role = "")
        {
            var users = _userManager.Users.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                users = users.Where(u => u.Email.Contains(searchTerm) || u.UserName.Contains(searchTerm));
            }

            var userList = await users.ToListAsync();

            // ✅ Load tất cả profiles một lần để tránh N+1
            var userIds = userList.Select(u => u.Id).ToList();
            var profiles = await _context.UserProfiles
                .Where(p => userIds.Contains(p.UserId))
                .ToDictionaryAsync(p => p.UserId);

            // Get roles for each user
            var userViewModels = new List<UserViewModel>();
            foreach (var user in userList)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var profile = profiles.GetValueOrDefault(user.Id);

                if (string.IsNullOrEmpty(role) || roles.Contains(role))
                {
                    userViewModels.Add(new UserViewModel
                    {
                        Id = user.Id,
                        Email = user.Email ?? "",
                        UserName = user.UserName ?? "",
                        EmailConfirmed = user.EmailConfirmed,
                        PhoneNumber = user.PhoneNumber ?? "",
                        LockoutEnd = user.LockoutEnd,
                        Roles = string.Join(", ", roles),
                        FullName = profile?.FullName ?? "N/A",
                        CreatedDate = profile?.CreatedDate ?? DateTime.Now
                    });
                }
            }

            ViewData["CurrentSearch"] = searchTerm;
            ViewData["CurrentRole"] = role;

            return View(userViewModels);
        }

        // GET: Admin/Users/Create
        public IActionResult Create()
        {
            // ✅ ONLY ADMIN CAN CREATE ADMIN ACCOUNTS
            ViewBag.PageTitle = "Tạo tài khoản Admin";
            ViewBag.PageDescription = "Thêm quản trị viên mới cho hệ thống";
            return View();
        }

        // POST: Admin/Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if email exists
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng!");
                    return View(model);
                }

                // Check if username exists
                var existingUsername = await _userManager.FindByNameAsync(model.UserName);
                if (existingUsername != null)
                {
                    ModelState.AddModelError("UserName", "Username đã được sử dụng!");
                    return View(model);
                }

                // Create user
                var user = new IdentityUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = true // Admin creates verified accounts
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Admin created new admin user: {user.Email}");

                    // ✅ ALWAYS ASSIGN ADMIN ROLE
                    await _userManager.AddToRoleAsync(user, "Admin");

                    // Create profile
                    var profile = new UserProfile
                    {
                        UserId = user.Id,
                        FullName = model.FullName,
                        Address = model.Address,
                        DateOfBirth = model.DateOfBirth,
                        Gender = model.Gender,
                        CreatedDate = DateTime.Now
                    };

                    _context.UserProfiles.Add(profile);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = $"Đã tạo tài khoản Admin {user.UserName} thành công!";
                    return RedirectToAction(nameof(Details), new { id = user.Id });
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }

            return View(model);
        }

        // GET: Admin/Users/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == id);
            var bookings = await _context.Bookings
                .Include(b => b.FootballField)
                    .ThenInclude(f => f.FieldType)
                .Include(b => b.TimeSlot)
                .Where(b => b.UserId == id)
                .OrderByDescending(b => b.BookingDate)
                .Take(10)
                .ToListAsync();

            var viewModel = new UserDetailViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                EmailConfirmed = user.EmailConfirmed,
                LockoutEnd = user.LockoutEnd,
                Roles = roles.ToList(),
                Profile = profile,
                RecentBookings = bookings,
                TotalBookings = await _context.Bookings.CountAsync(b => b.UserId == id),
                TotalSpent = await _context.Bookings
                    .Where(b => b.UserId == id && b.Status == BookingStatus.Completed)
                    .SumAsync(b => b.TotalPrice)
            };

            return View(viewModel);
        }

        // GET: Admin/Users/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == id);

            var viewModel = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email ?? "",
                UserName = user.UserName ?? "",
                PhoneNumber = user.PhoneNumber ?? "",
                IsAdmin = roles.Contains("Admin"),
                FullName = profile?.FullName ?? "",
                Address = profile?.Address ?? "",
                DateOfBirth = profile?.DateOfBirth,
                Gender = profile?.Gender ?? ""
            };

            return View(viewModel);
        }

        // POST: Admin/Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditUserViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null) return NotFound();

                // ✅ Kiểm tra email/username trùng
                var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingUserByEmail != null && existingUserByEmail.Id != id)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng!");
                    return View(model);
                }

                var existingUserByUsername = await _userManager.FindByNameAsync(model.UserName);
                if (existingUserByUsername != null && existingUserByUsername.Id != id)
                {
                    ModelState.AddModelError("UserName", "Username đã được sử dụng!");
                    return View(model);
                }

                // Update user info
                user.Email = model.Email;
                user.UserName = model.UserName;
                user.PhoneNumber = model.PhoneNumber;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    foreach (var error in updateResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }

                // Update roles
                var currentRoles = await _userManager.GetRolesAsync(user);
                var currentUserId = _userManager.GetUserId(User);
                
                if (model.IsAdmin && !currentRoles.Contains("Admin"))
                {
                    await _userManager.AddToRoleAsync(user, "Admin");
                }
                else if (!model.IsAdmin && currentRoles.Contains("Admin"))
                {
                    // ✅ Kiểm tra không cho tự hủy quyền admin của mình
                    if (id == currentUserId)
                    {
                        TempData["Error"] = "Bạn không thể tự hủy quyền Admin của chính mình!";
                        return RedirectToAction(nameof(Edit), new { id });
                    }

                    // ✅ Kiểm tra phải còn ít nhất 1 admin khác
                    var allAdmins = await _userManager.GetUsersInRoleAsync("Admin");
                    if (allAdmins.Count <= 1)
                    {
                        TempData["Error"] = "Hệ thống phải có ít nhất 1 Admin. Không thể hủy quyền!";
                        return RedirectToAction(nameof(Edit), new { id });
                    }

                    await _userManager.RemoveFromRoleAsync(user, "Admin");
                }

                // Update or create profile
                var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == id);
                if (profile == null)
                {
                    profile = new UserProfile { UserId = id };
                    _context.UserProfiles.Add(profile);
                }

                profile.FullName = model.FullName;
                profile.Address = model.Address;
                profile.DateOfBirth = model.DateOfBirth;
                profile.Gender = model.Gender;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật người dùng thành công!";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(model);
        }

        // POST: Admin/Users/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // ✅ Kiểm tra không cho xóa chính mình
            var currentUserId = _userManager.GetUserId(User);
            if (id == currentUserId)
            {
                TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình!";
                return RedirectToAction(nameof(Index));
            }

            // Check if user has bookings
            var hasBookings = await _context.Bookings.AnyAsync(b => b.UserId == id);
            if (hasBookings)
            {
                TempData["Error"] = "Không thể xóa người dùng có lịch sử đặt sân!";
                return RedirectToAction(nameof(Index));
            }

            // ✅ Kiểm tra nếu là admin cuối cùng
            var userRoles = await _userManager.GetRolesAsync(user);
            if (userRoles.Contains("Admin"))
            {
                var allAdmins = await _userManager.GetUsersInRoleAsync("Admin");
                if (allAdmins.Count <= 1)
                {
                    TempData["Error"] = "Không thể xóa Admin cuối cùng của hệ thống!";
                    return RedirectToAction(nameof(Index));
                }
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Xóa người dùng thành công!";
            }
            else
            {
                TempData["Error"] = "Có lỗi khi xóa người dùng!";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Users/ToggleLock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // ✅ Kiểm tra không cho khóa chính mình
            var currentUserId = _userManager.GetUserId(User);
            if (id == currentUserId)
            {
                TempData["Error"] = "Bạn không thể khóa tài khoản của chính mình!";
                return RedirectToAction(nameof(Details), new { id });
            }

            if (user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.Now)
            {
                // Unlock
                user.LockoutEnd = null;
                TempData["Success"] = "Đã mở khóa tài khoản!";
            }
            else
            {
                // Lock for 100 years
                user.LockoutEnd = DateTimeOffset.Now.AddYears(100);
                TempData["Success"] = "Đã khóa tài khoản!";
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    // View Models
    public class UserViewModel
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public string UserName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public bool EmailConfirmed { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public string Roles { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateTime CreatedDate { get; set; }
    }

    public class UserDetailViewModel
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public string UserName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public bool EmailConfirmed { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public List<string> Roles { get; set; } = new();
        public UserProfile? Profile { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
        public int TotalBookings { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class EditUserViewModel
    {
        public string Id { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string UserName { get; set; } = "";

        [Phone]
        public string PhoneNumber { get; set; } = "";

        public bool IsAdmin { get; set; }

        [Required]
        public string FullName { get; set; } = "";

        public string Address { get; set; } = "";

        public DateTime? DateOfBirth { get; set; }

        public string Gender { get; set; } = "";
    }

    public class CreateUserViewModel
    {
        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Username là bắt buộc")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username phải từ 3-50 ký tự")]
        [Display(Name = "Username")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6-100 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc")]
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; } = "";

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = "";

        [StringLength(200)]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; } = "";

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(10)]
        [Display(Name = "Giới tính")]
        public string Gender { get; set; } = "";
    }
}