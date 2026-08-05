using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;
using WebDemo.ViewModels;

namespace WebDemo.Controllers
{
    [Authorize(Policy = "RequireAdminRole")]
    public class UserRoleController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public UserRoleController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }

        // GET: UserRole
        public async Task<IActionResult> Index()
        {
            // Get users with their roles using joins
            var usersWithRoles = await _context.CaNhan
                .Select(user => new
                {
                    User = user,
                    Roles = _context.NguoiDungVaiTro
                        .Where(ur => ur.MaCaNhan == user.MaCaNhan)
                        .Join(_context.VaiTro,
                            ur => ur.MaVaiTro,
                            r => r.MaVaiTro,
                            (ur, r) => r.TenVaiTro)
                        .ToList()
                })
                .ToListAsync();

            // Transform to view model
            var viewModel = usersWithRoles.Select(x => new CaNhan
            {
                MaCaNhan = x.User.MaCaNhan,
                HoTenThuongDung = x.User.HoTenThuongDung,
                Email = x.User.Email,
            }).ToList();

            ViewBag.UserRoles = usersWithRoles.ToDictionary(x => x.User.MaCaNhan, x => string.Join(", ", x.Roles));

            return View(viewModel);
        }

        // GET: UserRole/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.CaNhan.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Get user's current roles
            var userRoles = await _context.NguoiDungVaiTro
                .Where(ur => ur.MaCaNhan == id)
                .Select(ur => ur.MaVaiTro)
                .ToListAsync();

            var allRoles = await _context.VaiTro.ToListAsync();

            var model = new UserRoleViewModel
            {
                MaCaNhan = user.MaCaNhan,
                HoTen = user.HoTenThuongDung,
                Email = user.Email,
                Roles = allRoles.Select(r => new RoleSelectionViewModel
                {
                    MaVaiTro = r.MaVaiTro,
                    TenVaiTro = r.TenVaiTro,
                    IsSelected = userRoles.Contains(r.MaVaiTro)
                }).ToList()
            };

            return View(model);
        }

        // POST: UserRole/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UserRoleViewModel model)
        {
            if (id != model.MaCaNhan)
            {
                return NotFound();
            }

            // Xóa tất cả vai trò hiện tại của người dùng
            var currentRoles = await _context.NguoiDungVaiTro
                .Where(ur => ur.MaCaNhan == id)
                .ToListAsync();

            _context.NguoiDungVaiTro.RemoveRange(currentRoles);

            // Thêm lại các vai trò được chọn
            foreach (var role in model.Roles.Where(r => r.IsSelected))
            {
                _context.NguoiDungVaiTro.Add(new NguoiDungVaiTro
                {
                    MaCaNhan = id,
                    MaVaiTro = role.MaVaiTro
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cập nhật vai trò thành công!";
            return RedirectToAction(nameof(Index));
        }
    }
}
