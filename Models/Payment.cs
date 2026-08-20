using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FootballFieldBooking_New.Models
{
    public enum PaymentMethod
    {
        Cash,           // Tiền mặt
        BankTransfer,   // Chuyển khoản
        EWallet         // Ví điện tử
    }

    public enum DepositType
    {
        None,           // Không đặt cọc (thanh toán tại chỗ)
        Percent50,      // Đặt cọc 50%
        Percent100      // Thanh toán 100%
    }

    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public PaymentMethod Method { get; set; }

        public bool IsPaid { get; set; } = false;

        // Đặt cọc
        public DepositType DepositType { get; set; } = DepositType.None;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DepositAmount { get; set; } = 0;

        // Biên lai chuyển khoản
        [StringLength(500)]
        public string? ReceiptImageUrl { get; set; }

        [StringLength(200)]
        public string? TransactionId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
        // Foreign Key
        [Required]
        public int BookingId { get; set; }

        // Navigation property
        public Booking Booking { get; set; } = null!;
    }
}