using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using QuanLyNhacCu.Data;

#nullable disable

namespace QuanLyNhacCu.Migrations
{
    [DbContext(typeof(QuanLyNhacCuContext))]
    [Migration("20261215005048_InitialCreate")]
    partial class InitialCreate
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("QuanLyNhacCu.Models.Category", b =>
                {
                    b.Property<int>("CategoryId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("CategoryId"));

                    b.Property<string>("Description")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Origin")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("CategoryId");

                    b.ToTable("Categories");

                    b.HasData(
                        new
                        {
                            CategoryId = 1,
                            Description = "Guitar, violin, cello...",
                            Name = "Đàn dây",
                            Origin = "Tây Ban Nha"
                        },
                        new
                        {
                            CategoryId = 2,
                            Description = "Trống, cajon, djembe...",
                            Name = "Bộ gõ",
                            Origin = "Châu Phi"
                        },
                        new
                        {
                            CategoryId = 3,
                            Description = "Đàn bầu, đàn tranh, sáo trúc...",
                            Name = "Nhạc cụ dân tộc",
                            Origin = "Việt Nam"
                        });
                });

            modelBuilder.Entity("QuanLyNhacCu.Models.Instrument", b =>
                {
                    b.Property<int>("InstrumentId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("InstrumentId"));

                    b.Property<int>("CategoryId")
                        .HasColumnType("int");

                    b.Property<string>("Material")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<decimal>("Price")
                        .HasColumnType("decimal(18,2)");

                    b.HasKey("InstrumentId");

                    b.HasIndex("CategoryId");

                    b.ToTable("Instruments");

                    b.HasData(
                        new
                        {
                            InstrumentId = 1,
                            CategoryId = 1,
                            Material = "Gỗ vân sam",
                            Name = "Guitar Classic Yamaha C40",
                            Price = 2500000m
                        },
                        new
                        {
                            InstrumentId = 2,
                            CategoryId = 1,
                            Material = "Gỗ phong",
                            Name = "Violin Suzuki 220",
                            Price = 7800000m
                        },
                        new
                        {
                            InstrumentId = 3,
                            CategoryId = 1,
                            Material = "Gỗ phong",
                            Name = "Cello Stentor",
                            Price = 18500000m
                        },
                        new
                        {
                            InstrumentId = 4,
                            CategoryId = 2,
                            Material = "Gỗ bạch dương",
                            Name = "Trống Cajon Meinl",
                            Price = 3200000m
                        },
                        new
                        {
                            InstrumentId = 5,
                            CategoryId = 2,
                            Material = "Gỗ, da dê",
                            Name = "Trống Djembe",
                            Price = 2100000m
                        },
                        new
                        {
                            InstrumentId = 6,
                            CategoryId = 2,
                            Material = "Gỗ, kim loại",
                            Name = "Bộ trống Jazz Pearl",
                            Price = 25000000m
                        },
                        new
                        {
                            InstrumentId = 7,
                            CategoryId = 3,
                            Material = "Gỗ ngô đồng",
                            Name = "Đàn bầu",
                            Price = 1800000m
                        },
                        new
                        {
                            InstrumentId = 8,
                            CategoryId = 3,
                            Material = "Gỗ ngô đồng",
                            Name = "Đàn tranh 16 dây",
                            Price = 4500000m
                        },
                        new
                        {
                            InstrumentId = 9,
                            CategoryId = 3,
                            Material = "Trúc",
                            Name = "Sáo trúc tone Rê",
                            Price = 250000m
                        },
                        new
                        {
                            InstrumentId = 10,
                            CategoryId = 3,
                            Material = "Gỗ trắc",
                            Name = "Đàn nguyệt",
                            Price = 3900000m
                        },
                        new
                        {
                            InstrumentId = 11,
                            CategoryId = 1,
                            Material = "Gỗ mahogany",
                            Name = "Ukulele Concert",
                            Price = 1200000m
                        },
                        new
                        {
                            InstrumentId = 12,
                            CategoryId = 2,
                            Material = "Nhựa, kim loại",
                            Name = "Tambourine",
                            Price = 350000m
                        });
                });

            modelBuilder.Entity("QuanLyNhacCu.Models.Instrument", b =>
                {
                    b.HasOne("QuanLyNhacCu.Models.Category", "Category")
                        .WithMany("Instruments")
                        .HasForeignKey("CategoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.Navigation("Category");
                });

            modelBuilder.Entity("QuanLyNhacCu.Models.Category", b =>
                {
                    b.Navigation("Instruments");
                });
#pragma warning restore 612, 618
        }
    }
}
