using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyNhacCu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Instruments",
                columns: table => new
                {
                    InstrumentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Material = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Instruments", x => x.InstrumentId);
                    table.ForeignKey(
                        name: "FK_Instruments_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name", "Origin" },
                values: new object[,]
                {
                    { 1, "Guitar, violin, cello...", "Đàn dây", "Tây Ban Nha" },
                    { 2, "Trống, cajon, djembe...", "Bộ gõ", "Châu Phi" },
                    { 3, "Đàn bầu, đàn tranh, sáo trúc...", "Nhạc cụ dân tộc", "Việt Nam" }
                });

            migrationBuilder.InsertData(
                table: "Instruments",
                columns: new[] { "InstrumentId", "CategoryId", "Material", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Gỗ vân sam", "Guitar Classic Yamaha C40", 2500000m },
                    { 2, 1, "Gỗ phong", "Violin Suzuki 220", 7800000m },
                    { 3, 1, "Gỗ phong", "Cello Stentor", 18500000m },
                    { 4, 2, "Gỗ bạch dương", "Trống Cajon Meinl", 3200000m },
                    { 5, 2, "Gỗ, da dê", "Trống Djembe", 2100000m },
                    { 6, 2, "Gỗ, kim loại", "Bộ trống Jazz Pearl", 25000000m },
                    { 7, 3, "Gỗ ngô đồng", "Đàn bầu", 1800000m },
                    { 8, 3, "Gỗ ngô đồng", "Đàn tranh 16 dây", 4500000m },
                    { 9, 3, "Trúc", "Sáo trúc tone Rê", 250000m },
                    { 10, 3, "Gỗ trắc", "Đàn nguyệt", 3900000m },
                    { 11, 1, "Gỗ mahogany", "Ukulele Concert", 1200000m },
                    { 12, 2, "Nhựa, kim loại", "Tambourine", 350000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Instruments_CategoryId",
                table: "Instruments",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Instruments");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
