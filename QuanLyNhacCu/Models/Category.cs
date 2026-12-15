using System.ComponentModel.DataAnnotations;

namespace QuanLyNhacCu.Models
{
    // Loại nhạc cụ (bên "một" trong quan hệ 1-N)
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên loại không được để trống")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên loại dài từ 2 đến 100 ký tự")]
        [Display(Name = "Tên loại")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Xuất xứ không được để trống")]
        [StringLength(100, ErrorMessage = "Xuất xứ tối đa 100 ký tự")]
        [Display(Name = "Xuất xứ")]
        public string Origin { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        // Navigation property: một Category có nhiều Instrument
        public virtual ICollection<Instrument> Instruments { get; set; } = new List<Instrument>();
    }
}
