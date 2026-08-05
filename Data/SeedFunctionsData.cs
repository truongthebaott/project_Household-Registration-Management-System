using Microsoft.EntityFrameworkCore;
using WebDemo.Models;

namespace WebDemo.Data
{
    public class SeedFunctionsData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new QuanLyHoKhauDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<QuanLyHoKhauDbContext>>()))
            {
                // Kiểm tra nếu đã có dữ liệu thì không thêm nữa
                if (context.ChucNang.Any())
                {
                    return; // Database đã được seed
                }

                context.ChucNang.AddRange(
            // Quản lý hệ thống (chỉ Admin)
            new ChucNang { TenChucNang = "Quản lý vai trò", MoTa = "Quản lý các vai trò trong hệ thống", TenController = "Role", TenAction = "Index" },
            new ChucNang { TenChucNang = "Thêm vai trò", MoTa = "Thêm vai trò mới", TenController = "Role", TenAction = "Create" },
            new ChucNang { TenChucNang = "Sửa vai trò", MoTa = "Sửa thông tin vai trò", TenController = "Role", TenAction = "Edit" },
            new ChucNang { TenChucNang = "Xóa vai trò", MoTa = "Xóa vai trò", TenController = "Role", TenAction = "Delete" },
            new ChucNang { TenChucNang = "Phân quyền người dùng", MoTa = "Phân quyền người dùng vào các vai trò", TenController = "UserRole", TenAction = "Index" },
            new ChucNang { TenChucNang = "Phân quyền chức năng", MoTa = "Phân quyền chức năng cho các vai trò", TenController = "Permission", TenAction = "Index" },

            // Quản lý loại hộ (Admin)
            new ChucNang { TenChucNang = "Xem loại hộ", MoTa = "Xem danh sách loại hộ gia đình", TenController = "HouseholdType", TenAction = "Index" },
            new ChucNang { TenChucNang = "Thêm loại hộ", MoTa = "Thêm loại hộ gia đình mới", TenController = "HouseholdType", TenAction = "Create" },
            new ChucNang { TenChucNang = "Sửa loại hộ", MoTa = "Sửa thông tin loại hộ gia đình", TenController = "HouseholdType", TenAction = "Edit" },
            new ChucNang { TenChucNang = "Xóa loại hộ", MoTa = "Xóa loại hộ gia đình", TenController = "HouseholdType", TenAction = "Delete" },

            // Quản lý hộ khẩu (Admin + Staff)
            new ChucNang { TenChucNang = "Xem hộ khẩu", MoTa = "Xem danh sách hộ khẩu", TenController = "Household", TenAction = "Index" },
            new ChucNang { TenChucNang = "Chi tiết hộ khẩu", MoTa = "Xem chi tiết hộ khẩu", TenController = "Household", TenAction = "Details" },
            new ChucNang { TenChucNang = "Thêm hộ khẩu", MoTa = "Thêm hộ khẩu mới", TenController = "Household", TenAction = "Create" },
            new ChucNang { TenChucNang = "Sửa hộ khẩu", MoTa = "Sửa thông tin hộ khẩu", TenController = "Household", TenAction = "Edit" },
            new ChucNang { TenChucNang = "Xóa hộ khẩu", MoTa = "Xóa hộ khẩu", TenController = "Household", TenAction = "Delete" },

            // Quản lý dân cư (Admin + Staff + Resident)
            new ChucNang { TenChucNang = "Xem dân cư", MoTa = "Xem danh sách dân cư", TenController = "Resident", TenAction = "Index" },
            new ChucNang { TenChucNang = "Chi tiết dân cư", MoTa = "Xem chi tiết thông tin dân cư", TenController = "Resident", TenAction = "Details" },
            new ChucNang { TenChucNang = "Thêm dân cư", MoTa = "Thêm dân cư mới", TenController = "Resident", TenAction = "Create" },
            new ChucNang { TenChucNang = "Sửa dân cư", MoTa = "Sửa thông tin dân cư", TenController = "Resident", TenAction = "Edit" },
            new ChucNang { TenChucNang = "Xóa dân cư", MoTa = "Xóa dân cư", TenController = "Resident", TenAction = "Delete" },

            // Quản lý bảo hiểm (Admin + Staff + Resident)
            new ChucNang { TenChucNang = "Xem bảo hiểm", MoTa = "Xem danh sách bảo hiểm", TenController = "Insurance", TenAction = "Index" },
            new ChucNang { TenChucNang = "Thêm bảo hiểm", MoTa = "Thêm bảo hiểm mới", TenController = "Insurance", TenAction = "Create" },
            new ChucNang { TenChucNang = "Sửa bảo hiểm", MoTa = "Sửa thông tin bảo hiểm", TenController = "Insurance", TenAction = "Edit" },
            new ChucNang { TenChucNang = "Xóa bảo hiểm", MoTa = "Xóa bảo hiểm", TenController = "Insurance", TenAction = "Delete" },

            // Tìm kiếm (Admin + Staff)
            new ChucNang { TenChucNang = "Tìm kiếm", MoTa = "Tìm kiếm thông tin", TenController = "SearchGLB", TenAction = "Index" },

            // Tài khoản (Tất cả)
            new ChucNang { TenChucNang = "Đổi mật khẩu", MoTa = "Đổi mật khẩu người dùng", TenController = "Account", TenAction = "ChangePassword" }
                );

                context.SaveChanges();
            }
        }
    }
}
