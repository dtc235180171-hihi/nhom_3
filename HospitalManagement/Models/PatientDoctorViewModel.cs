using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    // ViewModel kết hợp dữ liệu Doctor và Patient
    public class PatientDoctorViewModel
    {
        public int PatientId { get; set; }

        [Display(Name = "Bệnh nhân")]
        public string PatientName { get; set; } = string.Empty;

        [Display(Name = "Điện thoại")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Bác sĩ")]
        public string DoctorName { get; set; } = string.Empty;

        [Display(Name = "Chuyên khoa")]
        public string Specialty { get; set; } = string.Empty;
    }
}
