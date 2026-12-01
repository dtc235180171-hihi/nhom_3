using HospitalManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Data
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions<HospitalContext> options) : base(options) { }

        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<Patient> Patients => Set<Patient>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Quan hệ 1-N: Doctor (1) - Patient (N)
            modelBuilder.Entity<Patient>()
                .HasOne(p => p.Doctor)
                .WithMany(d => d.Patients)
                .HasForeignKey(p => p.DoctorId);

            // Dữ liệu mẫu
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { DoctorId = 1, Name = "Nguyễn Văn An", Specialty = "Nội khoa", Experience = 12 },
                new Doctor { DoctorId = 2, Name = "Trần Thị Bình", Specialty = "Nhi khoa", Experience = 8 },
                new Doctor { DoctorId = 3, Name = "Lê Minh Cường", Specialty = "Ngoại khoa", Experience = 15 }
            );
            modelBuilder.Entity<Patient>().HasData(
                new Patient { PatientId = 1, Name = "Phạm Thị Dung", Phone = "0912345678", Address = "Thái Nguyên", DoctorId = 1 },
                new Patient { PatientId = 2, Name = "Hoàng Văn Em", Phone = "0987654321", Address = "Hà Nội", DoctorId = 1 },
                new Patient { PatientId = 3, Name = "Vũ Thị Giang", Phone = "0901234567", Address = "Bắc Giang", DoctorId = 2 },
                new Patient { PatientId = 4, Name = "Đỗ Văn Hùng", Phone = "0934567890", Address = "Tuyên Quang", DoctorId = 3 }
            );
        }
    }
}
