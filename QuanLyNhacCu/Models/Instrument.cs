using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyNhacCu.Models
{
    // Nhạc cụ (bên "nhiều" trong quan hệ 1-N)
    public class Instrument
    {
        [Key]
        public int InstrumentId { get; set; }

        [Required(ErrorMessage = "Tên nhạc cụ không được để trống")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Tên nhạc cụ dài từ 2 đến 150 ký tự")]
        [Display(Name = "Tên nhạc cụ")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chất liệu không được để trống")]
        [StringLength(100, ErrorMessage = "Chất liệu tối đa 100 ký tự")]
        [Display(Name = "Chất liệu")]
        public string Material { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0, 1000000000, ErrorMessage = "Giá phải từ 0 đến 1.000.000.000")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Price { get; set; }

        // Khóa ngoại tới Category
        [Required(ErrorMessage = "Vui lòng chọn loại nhạc cụ")]
        [Display(Name = "Loại nhạc cụ")]
        public int CategoryId { get; set; }

        // Navigation property: mỗi Instrument thuộc về một Category
        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }
    }
}
