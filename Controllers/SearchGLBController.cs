using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.ViewModels;

namespace WebDemo.Controllers
{
    [Authorize]
    public class SearchGLBController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public SearchGLBController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }
        // Tìm kiếm chung - Cho phép Staff và Admin
        
        //[Authorize(Policy = "CanManageHousehold")] // Hoặc policy riêng cho tìm kiếm
        [Authorize(Policy = "CanSearch")]
        public IActionResult Index(string searchString)
        {
            var results = new SearchResultViewModel();

            if (!string.IsNullOrEmpty(searchString))
            {
                // Tìm kiếm theo CCCD hoặc Họ tên và JOIN với bảng hộ khẩu
                var caNhanResults = _context.CaNhan
                    .Where(c => c.MaCCCD.Contains(searchString) || c.HoTenThuongDung.Contains(searchString))
                    .Select(c => new SearchResultItem
                    {
                        MaCaNhan = c.MaCaNhan,
                        HoTen = c.HoTenThuongDung,
                        CCCD = c.MaCCCD,
                        DiaChi = c.NoiOHienTai ?? c.DangKyThuongTru ?? "Chưa cập nhật",
                        // Thêm join với bảng thành viên hộ khẩu
                        MaSoHoKhau = _context.ThanhVienHoKhau
                            .Where(t => t.MaCaNhan == c.MaCaNhan)
                            .Select(t => t.MaSoHoKhau)
                            .FirstOrDefault()
                    })
                    .ToList();

                // Tìm kiếm theo mã số hộ khẩu (giữ nguyên như cũ)
                var hoKhauResults = _context.HoKhau
                    .Where(h => h.MaSoHoKhau.Contains(searchString))
                    .Select(h => new SearchResultItem
                    {
                        MaSoHoKhau = h.MaSoHoKhau,
                        DiaChi = $"{h.DiaChiCuThe}, {h.PhuongXa}, {h.QuanHuyen}, {h.TinhThanh}"
                    })
                    .ToList();

                // Lấy thông tin thành viên của các hộ khẩu tìm được
                foreach (var item in hoKhauResults)
                {
                    var thanhVien = _context.ThanhVienHoKhau
                        .Include(t => t.CaNhan)
                        .Where(t => t.MaSoHoKhau == item.MaSoHoKhau)
                        .Select(t => new SearchResultItem
                        {
                            MaCaNhan = t.CaNhan.MaCaNhan,
                            HoTen = t.CaNhan.HoTenThuongDung,
                            CCCD = t.CaNhan.MaCCCD,
                            MaSoHoKhau = item.MaSoHoKhau,
                            DiaChi = item.DiaChi
                        })
                        .ToList();

                    results.Items.AddRange(thanhVien);
                }

                // Thêm kết quả tìm kiếm cá nhân vào danh sách
                results.Items.AddRange(caNhanResults);
                results.SearchString = searchString;
            }

            return View(results);
        }
        [Authorize(Policy = "CanViewResident")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Resident chỉ được xem thông tin của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                if (id != userId) return Forbid();
            }

            var model = new ResidentDetailViewModel();

            // Lấy thông tin cá nhân
            model.CaNhan = await _context.CaNhan
                .FirstOrDefaultAsync(m => m.MaCaNhan == id);

            if (model.CaNhan == null)
            {
                return NotFound();
            }

            // Lấy thông tin hộ khẩu nếu có
            model.ThanhVienHoKhau = await _context.ThanhVienHoKhau
                .Include(t => t.HoKhau)
                .ThenInclude(h => h.LoaiHoGiaDinh)
                .FirstOrDefaultAsync(t => t.MaCaNhan == id);

            if (model.ThanhVienHoKhau != null)
            {
                model.HoKhau = model.ThanhVienHoKhau.HoKhau;

                // Lấy tất cả thành viên trong hộ khẩu
                model.CacThanhVien = await _context.ThanhVienHoKhau
                    .Include(t => t.CaNhan)
                    .Where(t => t.MaSoHoKhau == model.ThanhVienHoKhau.MaSoHoKhau)
                    .OrderByDescending(t => t.VaiTro == "Chủ hộ")
                    .ThenBy(t => t.VaiTro)
                    .ToListAsync();
            }

            return View(model);
        }
    }
}
