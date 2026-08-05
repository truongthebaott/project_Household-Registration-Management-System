using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebDemo.Models;

namespace WebDemo.Data
{
    public class QuanLyHoKhauDbContext : DbContext
    {
       
        public QuanLyHoKhauDbContext(DbContextOptions<QuanLyHoKhauDbContext> options):base(options)
        {
            //Constructor này nhận một tham số DbContextOptions<QuanLyHoKhauDbContext> để cấu hình các tùy chọn cho DbContext.
            //:base(options) gọi constructor của lớp cơ sở (DbContext) với các tùy chọn đã được cấu hình.
            //Điều này cho phép dependency injection cung cấp các cấu hình kết nối database từ bên ngoài.
        }
        public DbSet<LoaiHoGiaDinh> LoaiHoGiaDinhs { get; set; }

        public DbSet<CaNhan> CaNhan { get; set; }
        
        public DbSet<HoKhau> HoKhau { get; set; }

        public DbSet<ThanhVienHoKhau> ThanhVienHoKhau { get; set; }

        public DbSet<VaiTro> VaiTro { get; set; }

        public DbSet<ChucNang> ChucNang { get; set; }

        public DbSet<PhanQuyen> PhanQuyen { get; set; }

        public DbSet<NguoiDungVaiTro> NguoiDungVaiTro { get; set; }

        public DbSet<BaoHiem> BaoHiem { get; set; }
       

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình quan hệ và ràng buộc
            modelBuilder.Entity<HoKhau>() 
                .HasOne(h => h.LoaiHoGiaDinh)//Mỗi HoKhau có một LoaiHoGiaDinh
                .WithMany()//Một LoaiHoGiaDinh có thể có nhiều HoKhau
                .HasForeignKey(h => h.MaLoaiHo)//Khóa ngoại là MaLoaiHo trong bảng HoKhau
                .OnDelete(DeleteBehavior.SetNull); //Khi LoaiHoGiaDinh bị xóa, set MaLoaiHo trong HoKhau thành NULL thay vì xóa luôn HoKhau
            
            //Cấu hình khóa chính cho ThanhVienHoKhau
            modelBuilder.Entity<ThanhVienHoKhau>()
            .HasKey(t => new { t.MaSoHoKhau, t.MaCaNhan }); // khóa chính gồm 2 cột: MaSoHoKhau và MaCaNhan

            // Cấu hình khóa chính cho PhanQuyen
            modelBuilder.Entity<PhanQuyen>()
                .HasKey(pq => new { pq.MaVaiTro, pq.MaChucNang });
            
            //Cấu hình khóa chính cho NguoiDungVaiTro
            modelBuilder.Entity<NguoiDungVaiTro>()
                .HasKey(ur => new { ur.MaCaNhan, ur.MaVaiTro }); 
        }
    }       
}
