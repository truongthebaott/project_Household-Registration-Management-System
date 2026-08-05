using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebDemo.Data;
using WebDemo.Models;
using WebDemo.ViewModels;

namespace WebDemo.Controllers
{
    [Authorize(Policy = "RequireAdminRole")]
    public class PermissionController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context;

        public PermissionController(QuanLyHoKhauDbContext context)
        {
            _context = context;
        }

        // GET: Permission
        public async Task<IActionResult> Index(int? roleId)
        {
            var viewModel = new PermissionViewModel
            {
                Roles = await _context.VaiTro.ToListAsync()
            };

            if (roleId.HasValue)
            {
                var role = await _context.VaiTro.FindAsync(roleId);
                if (role != null)
                {
                    viewModel.SelectedRoleId = role.MaVaiTro;
                    viewModel.SelectedRoleName = role.TenVaiTro;

                    // Lấy tất cả chức năng
                    var allFunctions = await _context.ChucNang.ToListAsync();

                    // Lấy các quyền đã được gán
                    var assignedPermissions = await _context.PhanQuyen
                        .Where(p => p.MaVaiTro == roleId && p.CoQuyen)
                        .Select(p => p.MaChucNang)
                        .ToListAsync();

                    viewModel.Permissions = allFunctions.Select(f => new PermissionSelectionViewModel
                    {
                        MaChucNang = f.MaChucNang,
                        TenChucNang = f.TenChucNang,
                        MoTa = f.MoTa,
                        IsSelected = assignedPermissions.Contains(f.MaChucNang)
                    }).ToList();
                }
            }

            return View(viewModel);
        }

        // POST: Permission/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(PermissionViewModel model)
        {
            if (model.SelectedRoleId == 0)
            {
                return NotFound();
            }

            // Xóa tất cả quyền hiện tại của vai trò này
            var existingPermissions = await _context.PhanQuyen
                .Where(p => p.MaVaiTro == model.SelectedRoleId)
                .ToListAsync();

            _context.PhanQuyen.RemoveRange(existingPermissions);

            // Thêm lại các quyền được chọn
            foreach (var permission in model.Permissions.Where(p => p.IsSelected))
            {
                _context.PhanQuyen.Add(new PhanQuyen
                {
                    MaVaiTro = model.SelectedRoleId,
                    MaChucNang = permission.MaChucNang,
                    CoQuyen = true
                });
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cập nhật quyền thành công!";
            return RedirectToAction(nameof(Index), new { roleId = model.SelectedRoleId });
        }
        // Phương thức để gán quyền mặc định
        public async Task AssignDefaultPermissions()
        {
            // Admin - Tất cả quyền
            var adminRole = await _context.VaiTro.FirstOrDefaultAsync(r => r.TenVaiTro == "Admin");
            if (adminRole != null)
            {
                var allFunctions = await _context.ChucNang.ToListAsync();
                foreach (var function in allFunctions)
                {
                    if (!await _context.PhanQuyen.AnyAsync(p => p.MaVaiTro == adminRole.MaVaiTro && p.MaChucNang == function.MaChucNang))
                    {
                        _context.PhanQuyen.Add(new PhanQuyen
                        {
                            MaVaiTro = adminRole.MaVaiTro,
                            MaChucNang = function.MaChucNang,
                            CoQuyen = true
                        });
                    }
                }
            }

            // Staff - Quyền cán bộ
            var staffRole = await _context.VaiTro.FirstOrDefaultAsync(r => r.TenVaiTro == "Staff");
            if (staffRole != null)
            {
                var staffPermissions = new List<string>
            {
                "Xem hộ khẩu", "Chi tiết hộ khẩu", "Thêm hộ khẩu", "Sửa hộ khẩu",
                "Xem dân cư", "Chi tiết dân cư", "Thêm dân cư", "Sửa dân cư",
                "Xem bảo hiểm", "Thêm bảo hiểm", "Sửa bảo hiểm",
                "Tìm kiếm", "Đổi mật khẩu"
            };

                foreach (var permissionName in staffPermissions)
                {
                    var function = await _context.ChucNang.FirstOrDefaultAsync(f => f.TenChucNang == permissionName);
                    if (function != null && !await _context.PhanQuyen.AnyAsync(p => p.MaVaiTro == staffRole.MaVaiTro && p.MaChucNang == function.MaChucNang))
                    {
                        _context.PhanQuyen.Add(new PhanQuyen
                        {
                            MaVaiTro = staffRole.MaVaiTro,
                            MaChucNang = function.MaChucNang,
                            CoQuyen = true
                        });
                    }
                }
            }

            // Resident - Quyền dân cư
            var residentRole = await _context.VaiTro.FirstOrDefaultAsync(r => r.TenVaiTro == "Resident");
            if (residentRole != null)
            {
                var residentPermissions = new List<string>
            {
                    "Chi tiết dân cư", "Sửa dân cư",
                    "Chi tiết hộ khẩu", "Sửa hộ khẩu",
                    "Xem bảo hiểm", "Đổi mật khẩu"
            };

                foreach (var permissionName in residentPermissions)
                {
                    var function = await _context.ChucNang.FirstOrDefaultAsync(f => f.TenChucNang == permissionName);
                    if (function != null && !await _context.PhanQuyen.AnyAsync(p => p.MaVaiTro == residentRole.MaVaiTro && p.MaChucNang == function.MaChucNang))
                    {
                        _context.PhanQuyen.Add(new PhanQuyen
                        {
                            MaVaiTro = residentRole.MaVaiTro,
                            MaChucNang = function.MaChucNang,
                            CoQuyen = true
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}

