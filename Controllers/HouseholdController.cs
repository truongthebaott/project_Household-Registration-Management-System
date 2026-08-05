using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;

using WebDemo.Models;
using WebDemo.ViewModels;
using static WebDemo.ViewModels.HoKhauCreateViewModel;


namespace WebDemo.Controllers
{
    [Authorize]
    public class HouseholdController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context; // dùng để làm việc với cơ sở dữ liệu thông qua Entity Framework Core (EF Core).

        public HouseholdController(QuanLyHoKhauDbContext context)
        {
            _context = context; // //Biếnn _context này sử 
        }
        // Xem danh sách hộ khẩu - Cho phép Staff và Admin
        //[Authorize(Policy = "CanManageHousehold")]
        [Authorize(Policy = "CanViewHousehold")]
        public IActionResult Index(string searchString,string address,int? loaiHoGiaDinh,bool? giaDinhVanHoa,bool? giaDinhCoCong,bool? hoKinhDoanh,bool? xuatKhauLaoDong)
        {
            IQueryable<HoKhau> query; //Khai báo một truy vấn có thể mở rộng, thao tác với bảng HoKhau trong cơ sở dữ liệu

            // Xử lý khác nhau cho Resident và Admin/Staff
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                // cho Resident
                var userId = int.Parse(User.FindFirstValue("MaCaNhan")); // Là phương thức lấy giá trị của claim đầu tiên có tên là "MaCaNhan"

                // Lấy danh sách hộ khẩu mà Resident này là thành viên (có thể là nhiều hộ)
                query = _context.ThanhVienHoKhau // truy vấn bảng ThanhVienHoKhau
                    .Where(t => t.MaCaNhan == userId) // chỉ lấy các dòng có mã cá nhân là userId
                    .Join(_context.HoKhau.Include(h => h.LoaiHoGiaDinh), // Join với bảng Hộ Khẩu và Include loại hộ
                        tv => tv.MaSoHoKhau, // MaSoHoKhau tùư bảng ThanhVienHoKhau
                        hk => hk.MaSoHoKhau, // MaSoHoKhau từ bảng HoKhau
                        (tv, hk) => hk) // trả về đối tượng hộ khẩu
                    .Distinct() // loại bỏ hộ khẩu trùng
                    .AsQueryable(); // để tiếp tục thêm Where, OrderBy nếu cần
            }
            else 
            {
                // cho Admin và Staff xem toàn bộ
                query = _context.HoKhau // truy vân tới bảng HoKhau
                    .Include(h => h.LoaiHoGiaDinh) // lấy thông tin Loại hộ gia đình
                    .AsQueryable();// // để tiếp tục thêm Where, OrderBy nếu cần
            }

            // Áp dụng các điều kiện tìm kiếm chung
            if (!string.IsNullOrEmpty(searchString)) // Kiểm tra xem biến searchString có rỗng hoặc null không.
            {
                query = query.Where(h => h.MaSoHoKhau.Contains(searchString)); // mã số hộ khẩu có chứa chuỗi searchString
                // Nếu người dùng nhập vào ô tìm kiếm chữ "HK123" thì nó sẽ ra "HK123"
                // Miễn là MaSoHoKhau chứa "HK123" thì sẽ được chọn.
            }

            if (!string.IsNullOrEmpty(address)) // Kiểm tra xem chuỗi address người dùng nhập có rỗng/null không. 
            {
                query = query.Where(h => // điều kiện lọc
                    h.DiaChiCuThe.Contains(address) || 
                    h.PhuongXa.Contains(address) ||
                    h.QuanHuyen.Contains(address) ||
                    h.TinhThanh.Contains(address));
            } //Truy vấn sẽ tìm kiếm theo tất cả thành phần địa chỉ của hộ khẩu

            if (loaiHoGiaDinh.HasValue) // chọn Loại hộ gia đình thì mới thực hiẹn câu lệnh
            {
                query = query.Where(h => h.MaLoaiHo == loaiHoGiaDinh.Value); // Lọc những hộ khẩu có MaLoaiHo trùng với loại hộ mà người dùng chọn.
            }

            if (giaDinhVanHoa.HasValue) 
            {
                query = query.Where(h => h.GiaDinhVanHoa == giaDinhVanHoa.Value);
            }

            if (giaDinhCoCong.HasValue)
            {
                query = query.Where(h => h.GiaDinhCoCong == giaDinhCoCong.Value);
            }

            if (hoKinhDoanh.HasValue)
            {
                query = query.Where(h => h.HoKinhDoanh == hoKinhDoanh.Value);
            }

            if (xuatKhauLaoDong.HasValue)
            {
                query = query.Where(h => h.XuatKhauLaoDong == xuatKhauLaoDong.Value);
            }

            // Chuẩn bị dữ liệu cho dropdown và giữ lại các giá trị tìm kiếm
            ViewBag.LoaiHoGiaDinhList = new SelectList(_context.LoaiHoGiaDinhs, "MaLoaiHo", "TenLoaiHo");
            ViewData["CurrentSearch"] = searchString;
            ViewData["CurrentAddress"] = address;
            ViewData["CurrentLoaiHo"] = loaiHoGiaDinh;
            ViewData["CurrentVanHoa"] = giaDinhVanHoa;
            ViewData["CurrentCoCong"] = giaDinhCoCong;
            ViewData["CurrentKinhDoanh"] = hoKinhDoanh;
            ViewData["CurrentXuatKhau"] = xuatKhauLaoDong;

            var hoKhauList = query.ToList();
            return View(hoKhauList); // Truyền vào View để hiển thị.
        }

        // GET: Household/Create
        // Tạo hộ khẩu mới - Cho phép Staff và Admin
        [Authorize(Policy = "CanManageHousehold")]
        public IActionResult Create()
        {
            var viewModel = new HoKhauCreateViewModel // tạo 1 viewmodel
            {
                HoKhau = new HoKhau(), // Khởi tạo rỗng một đối tượng HoKhau
                LoaiHoGiaDinhList = _context.LoaiHoGiaDinhs 
            .Select(l => new SelectListItem //Với mỗi dòng l trong bảng LoaiHoGiaDinhs, bạn tạo ra một đối tượng SelectListItem
            {
                Value = l.MaLoaiHo.ToString(), //// Giá trị thực gửi ID
                Text = l.TenLoaiHo //Văn bản hiển thị tên laoij hộ trên giao diện
            })
            };

            // Xử lý danh sách thành viên tùy theo role
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));  // Là phương thức lấy giá trị của claim đầu tiên có tên là "MaCaNhan"

                // Resident thấy chính mình và những người mình đã thêm
                viewModel.ThanhVien = _context.CaNhan // lấy dữ liệu từ bangr cá nhân
                    .Where(c => c.MaCaNhan == userId || //chính người đang đăng nhập.hoặc
                               c.CreatedBy == userId) //những người do người này tạo ra
                    .Select(c => new ThanhVienViewModel
                    {
                        MaCaNhan = c.MaCaNhan,
                        HoTen = c.HoTenThuongDung,
                        VaiTro = c.MaCaNhan == userId ? "Chủ hộ" : "Thành viên",
                        IsSelected = c.MaCaNhan == userId // Tự động chọn chính mình
                    }).ToList();
            }
            else
            {
                // Admin và Staff thấy toàn bộ
                viewModel.ThanhVien = _context.CaNhan
                    .Select(c => new ThanhVienViewModel
                    {
                        MaCaNhan = c.MaCaNhan,
                        HoTen = c.HoTenThuongDung,
                        VaiTro = "Thành viên",
                        IsSelected = false
                    }).ToList();
            }

            return View(viewModel);

        }

        // POST: Household/Create
        [Authorize(Policy = "CanManageHousehold")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HoKhauCreateViewModel viewModel)
        {
            if (ModelState.IsValid) // kiêmr tra đúng from dữ liệu 
            {
                // Kiểm tra mã hộ khẩu
                if (await _context.HoKhau.AnyAsync(h => h.MaSoHoKhau == viewModel.HoKhau.MaSoHoKhau))
                {
                    ModelState.AddModelError("HoKhau.MaSoHoKhau", "Mã số hộ khẩu đã tồn tại");
                    viewModel.LoaiHoGiaDinhList = await GetLoaiHoGiaDinhList();
                    return View(viewModel);
                }

                // Thêm hộ khẩu
                _context.Add(viewModel.HoKhau);
                await _context.SaveChangesAsync();

                // Thêm thành viên
                foreach (var tv in viewModel.ThanhVien.Where(t => t.IsSelected))
                {
                    _context.Add(new ThanhVienHoKhau
                    {
                        MaSoHoKhau = viewModel.HoKhau.MaSoHoKhau,
                        MaCaNhan = tv.MaCaNhan,
                        VaiTro = tv.VaiTro
                    });
                }
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm hộ khẩu mới thành công!";
                return RedirectToAction(nameof(Index));
            }

            viewModel.LoaiHoGiaDinhList = await GetLoaiHoGiaDinhList();
            return View(viewModel);
        }
        private async Task<IEnumerable<SelectListItem>> GetLoaiHoGiaDinhList()
        {
            return await _context.LoaiHoGiaDinhs
                .Select(l => new SelectListItem
                {
                    Value = l.MaLoaiHo.ToString(),
                    Text = l.TenLoaiHo
                }).ToListAsync();
        }

        // GET: Household/Edit/5
        // Sửa hộ khẩu - Cho phép Staff và Admin
        [Authorize(Policy = "CanManageHousehold")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Resident chỉ sửa được hộ khẩu của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var isMember = await _context.ThanhVienHoKhau
                    .AnyAsync(t => t.MaCaNhan == userId && t.MaSoHoKhau == id);

                if (!isMember) return Forbid();
            }

            // Lấy thông tin hộ khẩu
            var hoKhau = await _context.HoKhau
                .FirstOrDefaultAsync(h => h.MaSoHoKhau == id);

            if (hoKhau == null)
            {
                return NotFound();
            }

            // Lấy danh sách thành viên hiện tại của hộ khẩu
            var thanhVienHienTai = await _context.ThanhVienHoKhau
                .Where(t => t.MaSoHoKhau == id)
                .Select(t => t.MaCaNhan)
                .ToListAsync();

            // Tạo view model
            var viewModel = new HoKhauCreateViewModel
            {
                HoKhau = hoKhau,
                LoaiHoGiaDinhList = await GetLoaiHoGiaDinhList()
            };

            // Xử lý danh sách thành viên tùy theo role
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));

                // Resident chỉ thấy chính mình và những người mình đã thêm
                viewModel.ThanhVien = await _context.CaNhan
                    .Where(c => c.MaCaNhan == userId || c.CreatedBy == userId)
                    .Select(c => new ThanhVienViewModel
                    {
                        MaCaNhan = c.MaCaNhan,
                        HoTen = c.HoTenThuongDung,
                        VaiTro = _context.ThanhVienHoKhau
                            .FirstOrDefault(t => t.MaCaNhan == c.MaCaNhan && t.MaSoHoKhau == id) != null
                            ? _context.ThanhVienHoKhau
                                .FirstOrDefault(t => t.MaCaNhan == c.MaCaNhan && t.MaSoHoKhau == id).VaiTro
                            : "Thành viên",
                        IsSelected = thanhVienHienTai.Contains(c.MaCaNhan)
                    }).ToListAsync();
            }
            else
            {
                // Admin và Staff thấy toàn bộ
                viewModel.ThanhVien = await _context.CaNhan
                    .Select(c => new ThanhVienViewModel
                    {
                        MaCaNhan = c.MaCaNhan,
                        HoTen = c.HoTenThuongDung,
                        VaiTro = _context.ThanhVienHoKhau
                            .FirstOrDefault(t => t.MaCaNhan == c.MaCaNhan && t.MaSoHoKhau == id) != null
                            ? _context.ThanhVienHoKhau
                                .FirstOrDefault(t => t.MaCaNhan == c.MaCaNhan && t.MaSoHoKhau == id).VaiTro
                            : "Thành viên",
                        IsSelected = thanhVienHienTai.Contains(c.MaCaNhan)
                    }).ToListAsync();
            }

            return View(viewModel);

        }

        // POST: Household/Edit/5
        [Authorize(Policy = "CanManageHousehold")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, HoKhauCreateViewModel viewModel)
        {
            if (id != viewModel.HoKhau.MaSoHoKhau)
            {
                return NotFound();
            }

            // Resident chỉ sửa được hộ khẩu của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var isMember = await _context.ThanhVienHoKhau
                    .AnyAsync(t => t.MaCaNhan == userId && t.MaSoHoKhau == id);

                if (!isMember) return Forbid();

                // Kiểm tra các thành viên được chọn có phải do Resident này thêm không
                var invalidMembers = viewModel.ThanhVien
                    .Where(t => t.IsSelected && t.MaCaNhan != userId &&
                               !_context.CaNhan.Any(c => c.MaCaNhan == t.MaCaNhan && c.CreatedBy == userId))
                    .ToList();

                if (invalidMembers.Any())
                {
                    ModelState.AddModelError("", "Bạn chỉ có thể thêm những người bạn đã tạo vào hộ khẩu");
                    viewModel.LoaiHoGiaDinhList = await GetLoaiHoGiaDinhList();
                    return View(viewModel);
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Cập nhật thông tin hộ khẩu
                    _context.Update(viewModel.HoKhau);

                    // Xử lý thành viên
                    // 1. Xóa các thành viên cũ không được chọn
                    var thanhVienHienTai = await _context.ThanhVienHoKhau
                        .Where(t => t.MaSoHoKhau == id)
                        .ToListAsync();

                    var thanhVienMoi = viewModel.ThanhVien
                        .Where(t => t.IsSelected)
                        .Select(t => t.MaCaNhan)
                        .ToList();

                    foreach (var tv in thanhVienHienTai)
                    {
                        if (!thanhVienMoi.Contains(tv.MaCaNhan))
                        {
                            _context.ThanhVienHoKhau.Remove(tv);
                        }
                    }

                    // 2. Thêm thành viên mới hoặc cập nhật vai trò
                    foreach (var tv in viewModel.ThanhVien.Where(t => t.IsSelected))
                    {
                        var existingMember = await _context.ThanhVienHoKhau
                            .FirstOrDefaultAsync(t => t.MaCaNhan == tv.MaCaNhan && t.MaSoHoKhau == id);

                        if (existingMember == null)
                        {
                            // Thêm mới
                            _context.Add(new ThanhVienHoKhau
                            {
                                MaSoHoKhau = id,
                                MaCaNhan = tv.MaCaNhan,
                                VaiTro = tv.VaiTro
                            });
                        }
                        else
                        {
                            // Cập nhật vai trò nếu có thay đổi
                            if (existingMember.VaiTro != tv.VaiTro)
                            {
                                existingMember.VaiTro = tv.VaiTro;
                                _context.Update(existingMember);
                            }
                        }
                    }

                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Cập nhật hộ khẩu thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HoKhauExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            viewModel.LoaiHoGiaDinhList = await GetLoaiHoGiaDinhList();
            return View(viewModel);
        }

        // GET: Household/Delete/5
        [Authorize(Policy = "CanDeleteHousehold")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var hoKhau = await _context.HoKhau
                .Include(h => h.LoaiHoGiaDinh)
                .FirstOrDefaultAsync(m => m.MaSoHoKhau == id);

            if (hoKhau == null)
            {
                return NotFound();
            }

            // Lấy danh sách thành viên trong hộ
            var thanhVien = await _context.ThanhVienHoKhau
                .Include(t => t.CaNhan)
                .Where(t => t.MaSoHoKhau == id)
                .ToListAsync();

            ViewBag.ThanhVien = thanhVien;

            return View(hoKhau);
        }

        // POST: Household/Delete/5
        [Authorize(Policy = "CanDeleteHousehold")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            // Bắt đầu transaction để đảm bảo toàn vẹn dữ liệu
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Xóa tất cả thành viên trong hộ khẩu trước
                var thanhVien = await _context.ThanhVienHoKhau
                    .Where(t => t.MaSoHoKhau == id)
                    .ToListAsync();

                _context.ThanhVienHoKhau.RemoveRange(thanhVien);
                await _context.SaveChangesAsync();

                // Xóa hộ khẩu
                var hoKhau = await _context.HoKhau.FindAsync(id);
                if (hoKhau != null)
                {
                    _context.HoKhau.Remove(hoKhau);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                TempData["SuccessMessage"] = "Xóa hộ khẩu thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa hộ khẩu: " + ex.Message;
                return RedirectToAction(nameof(Delete), new { id });
            }
        }


        // GET: Household/Details/5
        [Authorize(Policy = "CanViewHousehold")]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Resident chỉ xem được hộ khẩu có liên quan đến mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var isRelated = await _context.ThanhVienHoKhau
                    .AnyAsync(t => t.MaCaNhan == userId && t.MaSoHoKhau == id);

                if (!isRelated) return Forbid();
            }

            var hoKhau = await _context.HoKhau
                .Include(h => h.LoaiHoGiaDinh)
                .FirstOrDefaultAsync(m => m.MaSoHoKhau == id);

            if (hoKhau == null)
            {
                return NotFound();
            }

            // Lấy danh sách thành viên trong hộ
            var thanhVien = await _context.ThanhVienHoKhau
                .Include(t => t.CaNhan)
                .Where(t => t.MaSoHoKhau == id)
                .OrderByDescending(t => t.VaiTro == "Chủ hộ")
                .ThenBy(t => t.VaiTro)
                .ToListAsync();

            ViewBag.ThanhVien = thanhVien;

            return View(hoKhau);
        }
        private bool HoKhauExists(string id)
        {
            return _context.HoKhau.Any(e => e.MaSoHoKhau == id);
        }
        
    }
}
