using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace FootballFieldBooking_New.Models
{
    public class UserProfile
    {
        [Key]
        public string UserId { get; set; } = null!;

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = "";

        [Phone]
        [Display(Name = "Số điện thoại")]
        public string? PhoneNumber { get; set; }

        [StringLength(500)]
        [Display(Name = "Địa chỉ đầy đủ")]
        public string? Address { get; set; }

        // ✅ NEW: Address components for Vietnam
        [StringLength(100)]
        [Display(Name = "Tỉnh/Thành phố")]
        public string? Province { get; set; }

        [StringLength(100)]
        [Display(Name = "Quận/Huyện")]
        public string? District { get; set; }

        [StringLength(100)]
        [Display(Name = "Phường/Xã")]
        public string? Ward { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(10)]
        [Display(Name = "Giới tính")]
        public string? Gender { get; set; } // Male, Female, Other

        [StringLength(500)]
        [Display(Name = "Avatar URL")]
        public string? AvatarUrl { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        public virtual IdentityUser User { get; set; } = null!;
    }
}