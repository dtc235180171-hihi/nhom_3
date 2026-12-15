using System.ComponentModel.DataAnnotations;

namespace QuanLyNhacCu.ViewModels
{
    // ViewModel kết hợp dữ liệu từ Instrument và Category để hiển thị
    public class InstrumentCategoryViewModel
    {
        public int InstrumentId { get; set; }

        [Display(Name = "Tên nhạc cụ")]
        public string InstrumentName { get; set; } = string.Empty;

        [Display(Name = "Chất liệu")]
        public string Material { get; set; } = string.Empty;

        [Display(Name = "Giá (VNĐ)")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        [Display(Name = "Loại nhạc cụ")]
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Xuất xứ")]
        public string Origin { get; set; } = string.Empty;

        [Display(Name = "Mô tả loại")]
        public string? CategoryDescription { get; set; }
    }

    // ViewModel cho trang danh sách: kết quả + tìm kiếm + phân trang + sắp xếp
    public class InstrumentIndexViewModel
    {
        public List<InstrumentCategoryViewModel> Items { get; set; } = new();
        public string? SearchString { get; set; }
        public string SortOrder { get; set; } = "name_asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
