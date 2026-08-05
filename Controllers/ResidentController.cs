using Microsoft.AspNetCore.Mvc;
using WebDemo.Models;
using System.Threading.Tasks;
using System;
using WebDemo.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace WebDemo.Controllers
{
    [Authorize]
    public class ResidentController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public ResidentController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }

        // GET: Resident
        // Xem danh sách - Staff và Admin
        //[Authorize(Policy = "CanManageResident")]
        [Authorize(Policy = "CanViewResident")]
        public async Task<IActionResult> Index(string searchString)
        {
            // Resident chỉ xem được chính mình và những người mình đã thêm
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));

                var query = _context.CaNhan
                    .Where(c => c.MaCaNhan == userId || c.CreatedBy == userId)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(searchString))
                {
                    query = query.Where(r =>
                        r.HoTenThuongDung.Contains(searchString) ||
                        r.MaCCCD.Contains(searchString));
                }

                return View(await query.ToListAsync());
            }

            // Admin và Staff xem toàn bộ
            var allResidents = _context.CaNhan.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                allResidents = allResidents.Where(r =>
                    r.HoTenThuongDung.Contains(searchString) ||
                    r.MaCCCD.Contains(searchString));
            }

            return View(await allResidents.ToListAsync());

        }

        // GET: Resident/Create
        // Tạo mới - Staff và Admin
        [Authorize(Policy = "CanManageResident")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Resident/Create
        [Authorize(Policy = "CanManageResident")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CaNhan model)
        {
            if (ModelState.IsValid)
            {
                // Nếu là Resident, gán thông tin người tạo
                if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
                {
                    var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                    model.CreatedBy = userId;
                }

                _context.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Thêm nhân khẩu mới thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);

        }

        // GET: Resident/Edit/5
        // Sửa - Resident có thể sửa thông tin cá nhân của mình
        [Authorize(Policy = "CanManageResident")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Resident chỉ sửa được chính mình và những người mình đã thêm
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var canEdit = await _context.CaNhan
                    .AnyAsync(c => c.MaCaNhan == id && (c.MaCaNhan == userId || c.CreatedBy == userId));

                if (!canEdit) return Forbid();
            }

            var caNhan = await _context.CaNhan.FindAsync(id);
            if (caNhan == null)
                return NotFound();

            return View(caNhan);

        }

        // POST: Resident/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CaNhan model)
        {
            if (id != model.MaCaNhan)
                return NotFound();

            // Resident chỉ sửa được chính mình và những người mình đã thêm
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var canEdit = await _context.CaNhan
                    .AnyAsync(c => c.MaCaNhan == id && (c.MaCaNhan == userId || c.CreatedBy == userId));

                if (!canEdit) return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Giữ lại giá trị CreatedBy khi cập nhật
                    var existingResident = await _context.CaNhan.AsNoTracking().FirstOrDefaultAsync(c => c.MaCaNhan == id);
                    if (existingResident != null)
                    {
                        model.CreatedBy = existingResident.CreatedBy;
                    }

                    _context.Update(model);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResidentExists(model.MaCaNhan))
                        return NotFound();
                    throw;
                }
            }
            return View(model);
        }

        // GET: Resident/Delete/5
        // Xóa - Chỉ Admin
        [Authorize(Policy = "CanDeleteResident")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resident = await _context.CaNhan
                .FirstOrDefaultAsync(m => m.MaCaNhan == id);
            if (resident == null)
            {
                return NotFound();
            }

            return View(resident);
        }

        // POST: Resident/Delete/5
        // Xóa - Chỉ Admin
        [Authorize(Policy = "CanDeleteResident")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var resident = await _context.CaNhan.FindAsync(id);
            if (resident != null)
            {
                _context.CaNhan.Remove(resident);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ResidentExists(int id)
        {
            return _context.CaNhan.Any(e => e.MaCaNhan == id);
        }

        [Authorize(Policy = "CanViewResident")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Resident chỉ xem được chính mình và những người mình đã thêm
            if (User.IsInRole("Resident") && !User.IsInRole("Admin") && !User.IsInRole("Staff"))
            {
                var userId = int.Parse(User.FindFirstValue("MaCaNhan"));
                var canView = await _context.CaNhan
                    .AnyAsync(c => c.MaCaNhan == id && (c.MaCaNhan == userId || c.CreatedBy == userId));

                if (!canView) return Forbid();
            }

            var caNhan = await _context.CaNhan.FindAsync(id);
            if (caNhan == null)
            {
                return NotFound();
            }

            return View(caNhan);
        }
    }
}
