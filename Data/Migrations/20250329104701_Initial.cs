using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebDemo.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaNhan",
                columns: table => new
                {
                    MaCaNhan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTenThuongDung = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaCCCD = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    NgayCap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoiCap = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HoTenKhaiSinh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoiSinh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NguyenQuan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DangKyThuongTru = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NoiOHienTai = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DanToc = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TonGiao = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgheNghiep = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgayMat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayKetNapDang = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoiKetNapDang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgayVaoDoan = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NoiVaoDoan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    VanHoaPhoThong = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HocHamHocVi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaNhan", x => x.MaCaNhan);
                });

            migrationBuilder.CreateTable(
                name: "LoaiHoGiaDinh",
                columns: table => new
                {
                    MaLoaiHo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiHo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiHoGiaDinh", x => x.MaLoaiHo);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CaNhan");

            migrationBuilder.DropTable(
                name: "LoaiHoGiaDinh");
        }
    }
}
