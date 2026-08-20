using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballFieldBooking_New.Models
{
    public enum AmenityCategory
    {
        Equipment,  // Dụng cụ thể thao
        Drink,      // Nước uống
        Snack       // Đồ ăn nhẹ
    }

    public class Amenity
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Tên tiện ích")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Loại")]
        public AmenityCategory Category { get; set; }

        [StringLength(100)]
        [Display(Name = "Icon")]
        public string? IconClass { get; set; } // Bootstrap icon class, e.g. "bi-dribbble"

        [Display(Name = "Còn hàng")]
        public bool IsAvailable { get; set; } = true;

        // Foreign Key - mỗi sân có tiện ích riêng
        [Required]
        [Display(Name = "Sân")]
        public int FootballFieldId { get; set; }

        // Navigation properties
        public FootballField FootballField { get; set; } = null!;
        public ICollection<BookingAmenity> BookingAmenities { get; set; } = new List<BookingAmenity>();
    }
}
