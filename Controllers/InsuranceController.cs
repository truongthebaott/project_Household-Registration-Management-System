using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;
using WebDemo.ViewModels;

namespace WebDemo.Controllers
{
    [Authorize]
    public class InsuranceController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public InsuranceController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }

        // GET: Insurance
        // Xem danh sách - Staff và Admin
        //[Authorize(Policy = "CanManageInsurance")]
        [Authorize(Policy = "CanViewInsurance")]
        public async Task<IActionResult> Index(string searchString)
        {
            // Resident chỉ xem được bảo hiểm của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var baoHiemList = await _context.BaoHiem
                    .Where(b => b.MaCaNhan == userId)
                    .Join(_context.CaNhan,
                        bh => bh.MaCaNhan,
                        cn => cn.MaCaNhan,
                        (bh, cn) => new BaoHiemViewModel
                        {
                            MaBaoHiem = bh.MaBaoHiem,
                            MaCaNhan = bh.MaCaNhan,
                            HoTenThuongDung = cn.HoTenThuongDung,
                            LoaiBaoHiem = bh.LoaiBaoHiem,
                            SoTheBaoHiem = bh.SoTheBaoHiem,
                            NgayDangKy = bh.NgayDangKy,
                            NgayHetHan = bh.NgayHetHan,
                            ThoiHanDangKy = bh.ThoiHanDangKy,
                            DonViThoiHan = bh.DonViThoiHan,
                            NoiDangKy = bh.NoiDangKy
                        })
                    .ToListAsync();

                return View(baoHiemList);
            }

            var query = _context.BaoHiem
                .Join(_context.CaNhan,
                    bh => bh.MaCaNhan,
                    cn => cn.MaCaNhan,
                    (bh, cn) => new BaoHiemViewModel
                    {
                        MaBaoHiem = bh.MaBaoHiem,
                        MaCaNhan = bh.MaCaNhan,
                        HoTenThuongDung = cn.HoTenThuongDung,
                        LoaiBaoHiem = bh.LoaiBaoHiem,
                        SoTheBaoHiem = bh.SoTheBaoHiem,
                        NgayDangKy = bh.NgayDangKy,
                        NgayHetHan = bh.NgayHetHan,
                        ThoiHanDangKy = bh.ThoiHanDangKy,
                        DonViThoiHan = bh.DonViThoiHan,
                        NoiDangKy = bh.NoiDangKy
                    });

            // Thêm điều kiện tìm kiếm nếu có
            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();
                query = query.Where(bh =>
                    bh.HoTenThuongDung.ToLower().Contains(searchString) ||
                    bh.SoTheBaoHiem.ToLower().Contains(searchString));
            }

            var baoHiems = await query
                .OrderByDescending(bh => bh.NgayDangKy)
                .ToListAsync();

            // Truyền searchString sang View để giữ lại giá trị tìm kiếm
            ViewData["CurrentFilter"] = searchString;

            return View(baoHiems);
        }

        // GET: Insurance/Create
        // Tạo mới - Staff và Admin
        [Authorize(Policy = "CanManageInsurance")]
        public async Task<IActionResult> Create()
        {   /*
            ViewBag.CaNhans = await _context.CaNhan
                .OrderBy(cn => cn.HoTenThuongDung)
                .ToListAsync();
            return View();
            */
            // Resident không được tạo bảo hiểm cho người khác
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                ViewBag.CaNhans = await _context.CaNhan
                    .Where(c => c.MaCaNhan == userId)
                    .OrderBy(c => c.HoTenThuongDung)
                    .ToListAsync();
            }
            else
            {
                ViewBag.CaNhans = await _context.CaNhan
                    .OrderBy(c => c.HoTenThuongDung)
                    .ToListAsync();
            }

            return View();
        }

        // POST: Insurance/Create
        // Tạo mới - Staff và Admin
        [Authorize(Policy = "CanManageInsurance")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaCaNhan,LoaiBaoHiem,SoTheBaoHiem,ThoiHanDangKy,DonViThoiHan,NoiDangKy,NgayDangKy")] BaoHiem baoHiem)
        {
            // Resident chỉ được tạo bảo hiểm cho chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                if (baoHiem.MaCaNhan != userId)
                {
                    return Forbid();
                }
            }
            if (ModelState.IsValid)
            {
                // Kiểm tra số thẻ bảo hiểm đã tồn tại chưa
                if (await _context.BaoHiem.AnyAsync(bh => bh.SoTheBaoHiem == baoHiem.SoTheBaoHiem))
                {
                    ModelState.AddModelError("SoTheBaoHiem", "Số thẻ bảo hiểm đã tồn tại");
                    ViewBag.CaNhans = await _context.CaNhan.OrderBy(cn => cn.HoTenThuongDung).ToListAsync();
                    return View(baoHiem);
                }

                // Tính ngày hết hạn
                baoHiem.NgayHetHan = baoHiem.DonViThoiHan == "Năm"
                    ? baoHiem.NgayDangKy.AddYears(baoHiem.ThoiHanDangKy)
                    : baoHiem.NgayDangKy.AddMonths(baoHiem.ThoiHanDangKy);

                baoHiem.NgayTao = DateTime.Now;

                _context.Add(baoHiem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CaNhans = await _context.CaNhan.OrderBy(cn => cn.HoTenThuongDung).ToListAsync();
            return View(baoHiem);
        }

        // GET: Insurance/Edit/5
        // Sửa - Staff và Admin
        [Authorize(Policy = "CanManageInsurance")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHiem = await _context.BaoHiem.FindAsync(id);
            if (baoHiem == null)
            {
                return NotFound();
            }

            // Resident chỉ được sửa bảo hiểm của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                if (baoHiem.MaCaNhan != userId) return Forbid();
            }

            ViewBag.CaNhan = await _context.CaNhan
                .Where(cn => cn.MaCaNhan == baoHiem.MaCaNhan)
                .Select(cn => cn.HoTenThuongDung)
                .FirstOrDefaultAsync();

            return View(baoHiem);
        }

        // POST: Insurance/Edit/5
        // Sửa - Staff và Admin
        [Authorize(Policy = "CanManageInsurance")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaBaoHiem,MaCaNhan,LoaiBaoHiem,SoTheBaoHiem,ThoiHanDangKy,DonViThoiHan,NoiDangKy,NgayDangKy")] BaoHiem baoHiem)
        {
            if (id != baoHiem.MaBaoHiem)
            {
                return NotFound();
            }

            // Resident chỉ được sửa bảo hiểm của chính mình
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                if (baoHiem.MaCaNhan != userId) return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra số thẻ bảo hiểm đã tồn tại chưa (trừ bản ghi hiện tại)
                    if (await _context.BaoHiem.AnyAsync(bh => bh.SoTheBaoHiem == baoHiem.SoTheBaoHiem && bh.MaBaoHiem != baoHiem.MaBaoHiem))
                    {
                        ModelState.AddModelError("SoTheBaoHiem", "Số thẻ bảo hiểm đã tồn tại");
                        ViewBag.CaNhan = await _context.CaNhan
                            .Where(cn => cn.MaCaNhan == baoHiem.MaCaNhan)
                            .Select(cn => cn.HoTenThuongDung)
                            .FirstOrDefaultAsync();
                        return View(baoHiem);
                    }

                    // Tính ngày hết hạn
                    baoHiem.NgayHetHan = baoHiem.DonViThoiHan == "Năm"
                        ? baoHiem.NgayDangKy.AddYears(baoHiem.ThoiHanDangKy)
                        : baoHiem.NgayDangKy.AddMonths(baoHiem.ThoiHanDangKy);

                    _context.Update(baoHiem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BaoHiemExists(baoHiem.MaBaoHiem))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CaNhan = await _context.CaNhan
                .Where(cn => cn.MaCaNhan == baoHiem.MaCaNhan)
                .Select(cn => cn.HoTenThuongDung)
                .FirstOrDefaultAsync();
            return View(baoHiem);
        }

        // GET: Insurance/Delete/5
        // Xóa - Chỉ Admin
        [Authorize(Policy = "CanDeleteInsurance")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var baoHiem = await _context.BaoHiem
                .Join(_context.CaNhan,
                    bh => bh.MaCaNhan,
                    cn => cn.MaCaNhan,
                    (bh, cn) => new BaoHiemViewModel
                    {
                        MaBaoHiem = bh.MaBaoHiem,
                        MaCaNhan = bh.MaCaNhan,
                        HoTenThuongDung = cn.HoTenThuongDung,
                        LoaiBaoHiem = bh.LoaiBaoHiem,
                        SoTheBaoHiem = bh.SoTheBaoHiem,
                        NgayDangKy = bh.NgayDangKy,
                        NgayHetHan = bh.NgayHetHan,
                        ThoiHanDangKy = bh.ThoiHanDangKy,
                        DonViThoiHan = bh.DonViThoiHan,
                        NoiDangKy = bh.NoiDangKy
                    })
                .FirstOrDefaultAsync(bh => bh.MaBaoHiem == id);

            if (baoHiem == null)
            {
                return NotFound();
            }

            return View(baoHiem);
        }

        // POST: Insurance/Delete/5
        // Xóa - Chỉ Admin
        [Authorize(Policy = "CanDeleteInsurance")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var baoHiem = await _context.BaoHiem.FindAsync(id);
            _context.BaoHiem.Remove(baoHiem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BaoHiemExists(int id)
        {
            return _context.BaoHiem.Any(e => e.MaBaoHiem == id);
        }
    }
}
