using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballFieldBooking_New.Models
{
    public class FootballField
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty; // "Sân A1", "Sân B2"

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty; // "Khu A, Tầng 1"

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;

        // Foreign Keys
        public int FieldTypeId { get; set; }

        [Display(Name = "Danh mục sân")]
        public int CategoryId { get; set; }

        // ✅ STORED RATING PROPERTIES (Saved to DB for performance)
        [Display(Name = "Đánh giá trung bình")]
        [Column(TypeName = "decimal(3,2)")]
        public double AverageRating { get; set; } = 0;

        [Display(Name = "Số lượng đánh giá")]
        public int TotalReviews { get; set; } = 0;

        // Navigation properties
        public FieldType FieldType { get; set; } = null!;
        public FieldCategory Category { get; set; } = null!;
        public ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();
    }
}