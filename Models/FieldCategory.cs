using System.ComponentModel.DataAnnotations;

namespace FootballFieldBooking_New.Models
{
    public class FieldCategory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Danh mục")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Thứ tự hiển thị")]
        public int SortOrder { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; } = true;

        public ICollection<FootballField> FootballFields { get; set; } = new List<FootballField>();
        public ICollection<FieldType> FieldTypes { get; set; } = new List<FieldType>();
    }
}
