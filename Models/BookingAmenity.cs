using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballFieldBooking_New.Models
{
    public class BookingAmenity
    {
        public int Id { get; set; }

        [Required]
        public int BookingId { get; set; }

        [Required]
        public int AmenityId { get; set; }

        [Required]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } = 1;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Đơn giá")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Thành tiền")]
        public decimal TotalPrice { get; set; }

        // Navigation properties
        public Booking Booking { get; set; } = null!;
        public Amenity Amenity { get; set; } = null!;
    }
}
