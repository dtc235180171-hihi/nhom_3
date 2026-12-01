using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên bác sĩ")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên từ 2 đến 100 ký tự")]
        [Display(Name = "Tên bác sĩ")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập chuyên khoa")]
        [StringLength(100)]
        [Display(Name = "Chuyên khoa")]
        public string Specialty { get; set; } = string.Empty;

        [Range(0, 50, ErrorMessage = "Kinh nghiệm từ 0 đến 50 năm")]
        [Display(Name = "Kinh nghiệm (năm)")]
        public int Experience { get; set; }

        // Navigation property: 1 bác sĩ - nhiều bệnh nhân
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    }
}
