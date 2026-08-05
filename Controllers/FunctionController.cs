/*
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    [Authorize(Policy = "RequireAdminRole")]
    public class FunctionController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context; // dùng để làm việc với cơ sở dữ liệu thông qua Entity Framework Core (EF Core).

        public FunctionController(QuanLyHoKhauDbContext context)
        {
            _context = context; //Biến _context này sẽ được dùng để truy xuất cơ sở dữ liệu trong các Action
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.ChucNang.ToListAsync());
            // _context.ChucNang.ToListAsync():Lấy tất cả bản ghi từ bảng ChucNang trong database
            // rồi trả về views với dữ liệu là danh sách chức năng
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ChucNang chucNang)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chucNang);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chucNang);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chucNang = await _context.ChucNang.FindAsync(id);
            if (chucNang == null)
            {
                return NotFound();
            }
            return View(chucNang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ChucNang chucNang)
        {
            if (id != chucNang.MaChucNang)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chucNang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChucNangExists(chucNang.MaChucNang))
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
            return View(chucNang);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chucNang = await _context.ChucNang
                .FirstOrDefaultAsync(m => m.MaChucNang == id);
            if (chucNang == null)
            {
                return NotFound();
            }

            return View(chucNang);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chucNang = await _context.ChucNang.FindAsync(id);
            _context.ChucNang.Remove(chucNang);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChucNangExists(int id)
        {
            return _context.ChucNang.Any(e => e.MaChucNang == id);
        }
    }
}
*/
