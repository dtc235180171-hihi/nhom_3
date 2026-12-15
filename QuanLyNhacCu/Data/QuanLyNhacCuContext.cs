using Microsoft.EntityFrameworkCore;
using QuanLyNhacCu.Models;

namespace QuanLyNhacCu.Data
{
    public class QuanLyNhacCuContext : DbContext
    {
        public QuanLyNhacCuContext(DbContextOptions<QuanLyNhacCuContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Instrument> Instruments => Set<Instrument>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình quan hệ 1-N: Category (1) - Instrument (N)
            modelBuilder.Entity<Instrument>()
                .HasOne(i => i.Category)
                .WithMany(c => c.Instruments)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // không cho xóa loại khi còn nhạc cụ

            // Dữ liệu mẫu
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Đàn dây", Origin = "Tây Ban Nha", Description = "Guitar, violin, cello..." },
                new Category { CategoryId = 2, Name = "Bộ gõ", Origin = "Châu Phi", Description = "Trống, cajon, djembe..." },
                new Category { CategoryId = 3, Name = "Nhạc cụ dân tộc", Origin = "Việt Nam", Description = "Đàn bầu, đàn tranh, sáo trúc..." }
            );

            modelBuilder.Entity<Instrument>().HasData(
                new Instrument { InstrumentId = 1, Name = "Guitar Classic Yamaha C40", Material = "Gỗ vân sam", Price = 2500000, CategoryId = 1 },
                new Instrument { InstrumentId = 2, Name = "Violin Suzuki 220", Material = "Gỗ phong", Price = 7800000, CategoryId = 1 },
                new Instrument { InstrumentId = 3, Name = "Cello Stentor", Material = "Gỗ phong", Price = 18500000, CategoryId = 1 },
                new Instrument { InstrumentId = 4, Name = "Trống Cajon Meinl", Material = "Gỗ bạch dương", Price = 3200000, CategoryId = 2 },
                new Instrument { InstrumentId = 5, Name = "Trống Djembe", Material = "Gỗ, da dê", Price = 2100000, CategoryId = 2 },
                new Instrument { InstrumentId = 6, Name = "Bộ trống Jazz Pearl", Material = "Gỗ, kim loại", Price = 25000000, CategoryId = 2 },
                new Instrument { InstrumentId = 7, Name = "Đàn bầu", Material = "Gỗ ngô đồng", Price = 1800000, CategoryId = 3 },
                new Instrument { InstrumentId = 8, Name = "Đàn tranh 16 dây", Material = "Gỗ ngô đồng", Price = 4500000, CategoryId = 3 },
                new Instrument { InstrumentId = 9, Name = "Sáo trúc tone Rê", Material = "Trúc", Price = 250000, CategoryId = 3 },
                new Instrument { InstrumentId = 10, Name = "Đàn nguyệt", Material = "Gỗ trắc", Price = 3900000, CategoryId = 3 },
                new Instrument { InstrumentId = 11, Name = "Ukulele Concert", Material = "Gỗ mahogany", Price = 1200000, CategoryId = 1 },
                new Instrument { InstrumentId = 12, Name = "Tambourine", Material = "Nhựa, kim loại", Price = 350000, CategoryId = 2 }
            );
        }
    }
}
