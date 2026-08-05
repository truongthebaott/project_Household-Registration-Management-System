using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;

namespace WebDemo.Controllers
{
    [Authorize(Policy = "CanManageHousehold")] // Staff và Admin có thể quản lý loại hộ
    public class HouseholdTypeController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public HouseholdTypeController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }

        // Thêm action Index
        public IActionResult Index()
        {
            var householdTypes = _context.LoaiHoGiaDinhs.ToList();
            return View(householdTypes);
        }

        // GET: HouseholdType/Create
        [Authorize(Policy = "RequireAdminRole")] // Chỉ Admin có thể tạo loại hộ mới
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(LoaiHoGiaDinh model)
        {
            if (ModelState.IsValid)
            {
                _context.LoaiHoGiaDinhs.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index"); // Chuyển hướng về Index sau khi tạo
            }
            return View(model);
        }
        // GET: HouseholdType/Edit
        [Authorize(Policy = "RequireAdminRole")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiHoGiaDinh = _context.LoaiHoGiaDinhs.Find(id);
            if (loaiHoGiaDinh == null)
            {
                return NotFound();
            }
            return View(loaiHoGiaDinh);
        }

        // POST: HouseholdType/Edit/5
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("MaLoaiHo,TenLoaiHo")] LoaiHoGiaDinh model)
        {
            if (id != model.MaLoaiHo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiHoGiaDinhExists(model.MaLoaiHo))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(model);
        }

        // GET: HouseholdType/Delete/5
        [Authorize(Policy = "RequireAdminRole")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiHoGiaDinh = _context.LoaiHoGiaDinhs
                .FirstOrDefault(m => m.MaLoaiHo == id);
            if (loaiHoGiaDinh == null)
            {
                return NotFound();
            }

            return View(loaiHoGiaDinh);
        }

        // POST: HouseholdType/Delete/5
        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var loaiHoGiaDinh = _context.LoaiHoGiaDinhs.Find(id);
            _context.LoaiHoGiaDinhs.Remove(loaiHoGiaDinh);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiHoGiaDinhExists(int id)
        {
            return _context.LoaiHoGiaDinhs.Any(e => e.MaLoaiHo == id);
        }
    }
}
