using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;
using WebDemo.ViewModels;

namespace WebDemo.Controllers
{
    [Authorize] // Yêu c?u ng??i dùng ph?i ??ng nh?p m?i truy c?p controller này.
    public class HomeController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context; // dùng ?? làm vi?c v?i c? s? d? li?u thông qua Entity Framework Core (EF Core).
        public HomeController(QuanLyHoKhauDbContext context)
        {
            _context = context; //Bi?n _context này s? ???c dùng ?? truy xu?t c? s? d? li?u
        }

        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated) // ki?m tra xem ng dùng ?ã ??ng nh?p ch?a
            {
                return View(); // tr? v? view n?u ch ??ng nh?p
            }

            var userIdClaim = User.FindFirstValue("MaCaNhan"); //L?y claim tên MaCaNhan t? ng??i dùng ?ã ??ng nh?p.
            if (string.IsNullOrEmpty(userIdClaim))// n?u null
            {
                return View(); // tr? v? view
            }

            var userId = int.Parse(userIdClaim); // ID ng??ii ddùng trong claim.
            var model = new ResidentDetailViewModel(); //ViewModel ch?a t?t c? d? li?u c?n thi?t cho View

            // L?y  thông tin cá nhân
            model.CaNhan = await _context.CaNhan // truy v?nn b?ngng CaNhan trong DB
                .FirstOrDefaultAsync(m => m.MaCaNhan == userId); // L?y dòng ??u tiên có MaCaNhan trùng v?ii userId

            if (model.CaNhan == null) // ko có ai 
            {
                return View(); // tr? v? view ko x? lí 
            }

            // l?y thông tin h? kh?u nêú có
            model.ThanhVienHoKhau = await _context.ThanhVienHoKhau // truy c?p b?ng thành viên h? kh?u 
                .Include(t => t.HoKhau) //  l?y thông tin HoKhau liên quan.
                .ThenInclude(h => h.LoaiHoGiaDinh)//l?y luôn thông tin LoaiHoGiaDinh trong HoKhau.
                .FirstOrDefaultAsync(t => t.MaCaNhan == userId); // Ch? l?yy dòng có MaCaNhan trùng.

            if (model.ThanhVienHoKhau != null) //n?u t?n t?i
            {
                model.HoKhau = model.ThanhVienHoKhau.HoKhau; //N?u ng??i dùng hi?n t?i là m?t thành viên c?a m?t h? kh?u nào ?ó,
                                                             // thì ta s? l?y h? kh?u mà ng??i ?ó thu?c v?, và
                                                             //gán vào thu?c tính HoKhau c?a model hi?n t?i.

                model.CacThanhVien = await _context.ThanhVienHoKhau // l?y danh sách thành viên trong cùng h? kh?u
                    .Include(t => t.CaNhan)// l?yy thông tin cá nhân t?ngng ng??i
                    .Where(t => t.MaSoHoKhau == model.ThanhVienHoKhau.MaSoHoKhau) // L?yy toàn b? thành viên cùng mã h? kh?uu (MaSoHoKhau) trong b?ng ThanhVienHoKhau
                    .OrderByDescending(t => t.VaiTro == "Ch? h?") // s?p x?p danh sách sao cho nh?ng ng??i có vai trò là "Ch? h?" s? ???c ??a lên ??u danh sách
                    .ThenBy(t => t.VaiTro)// sau ?ó là nh?ngng vai trò khác
                    .ToListAsync(); // tr? v? danh sách th?a ?i?u ki?n
            }

            return View(model); // tr? v? view
        }
    }
}
