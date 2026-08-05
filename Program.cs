using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using WebDemo.Controllers;
using WebDemo.Data;
using WebDemo.Models;

//Khởi tạo ứng dụng
var builder = WebApplication.CreateBuilder(args);

// Dependency Injection
builder.Services.AddDbContext<QuanLyHoKhauDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QuanLyHoKhauConnection"))) ;

// Cấu hình Authentication (Xác thực)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
options.AccessDeniedPath = "/Account/AccessDenied";
options.ExpireTimeSpan = TimeSpan.FromDays(30);
    });


// Cấu hình Authorization (Phân quyền)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireStaffRole", policy => policy.RequireRole("Admin", "Staff"));
    options.AddPolicy("RequireResidentRole", policy => policy.RequireRole("Admin", "Staff", "Resident"));
   
    // Policy theo chức năng cụ thể
    options.AddPolicy("CanViewHousehold", policy => policy.RequireRole("Admin", "Staff" , "Resident")); // đã thêm "Resident"
    options.AddPolicy("CanManageHousehold", policy => policy.RequireRole("Admin", "Staff" , "Resident")); // đã thêm "Resident"
    options.AddPolicy("CanDeleteHousehold", policy => policy.RequireRole("Admin"));

    options.AddPolicy("CanViewResident", policy => policy.RequireRole("Admin", "Staff" , "Resident")); // đã thêm "Resident"
    options.AddPolicy("CanManageResident", policy => policy.RequireRole("Admin", "Staff" , "Resident")); // đã thêm "Resident"
    options.AddPolicy("CanDeleteResident", policy => policy.RequireRole("Admin"));

    options.AddPolicy("CanViewInsurance", policy => policy.RequireRole("Admin", "Staff", "Resident"));
    options.AddPolicy("CanManageInsurance", policy => policy.RequireRole("Admin", "Staff"));
    options.AddPolicy("CanDeleteInsurance", policy => policy.RequireRole("Admin"));

    options.AddPolicy("CanSearch", policy => policy.RequireRole("Admin", "Staff"));

    options.AddPolicy("CanChangePassword", policy => policy.RequireRole("Admin", "Staff", "Resident"));

    options.AddPolicy("CanManageRoles", policy => policy.RequireRole("Admin"));
    options.AddPolicy("CanManagePermissions", policy => policy.RequireRole("Admin"));

});



// Cấu hình MVC
builder.Services.AddControllersWithViews();

//Xây dựng ứng dụng
var app = builder.Build();


// Khởi tạo dữ liệu seed
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<QuanLyHoKhauDbContext>();
        context.Database.EnsureCreated();
        // Gọi seed data cho chức năng
        SeedFunctionsData.Initialize(services);
        // Kiểm tra và tạo vai trò nếu chưa có
        if (!context.VaiTro.Any())
        {
            var adminRole = new VaiTro { TenVaiTro = "Admin", MoTa = "Quản trị hệ thống" };
            var staffRole = new VaiTro { TenVaiTro = "Staff", MoTa = "Cán bộ quản lý" };
            var residentRole = new VaiTro { TenVaiTro = "Resident", MoTa = "Dân cư" };

            context.VaiTro.AddRange(adminRole, staffRole, residentRole);
            await context.SaveChangesAsync();
            
            // Gán quyền mặc định
            var permissionController = new PermissionController(context);
            await permissionController.AssignDefaultPermissions();
        }

        // Tạo admin mặc định nếu chưa có
        if (!context.CaNhan.Any(u => u.Email == "admin@example.com"))
        {
            var adminUser = new CaNhan
            {
                HoTenThuongDung = "Quản trị viên",
                MaCCCD = "000000000000",
                NgaySinh = new DateTime(1990, 1, 1),
                Email = "admin@example.com",
                MatKhau = "Admin@123",
                GioiTinh = "Nam"
            };

            context.CaNhan.Add(adminUser);
            await context.SaveChangesAsync();

            // Gán vai trò admin
            var adminRole = await context.VaiTro.FirstOrDefaultAsync(r => r.TenVaiTro == "Admin");
            if (adminRole != null)
            {
                context.NguoiDungVaiTro.Add(new NguoiDungVaiTro
                {
                    MaCaNhan = adminUser.MaCaNhan,
                    MaVaiTro = adminRole.MaVaiTro
                });
                await context.SaveChangesAsync();
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while creating the admin account.");
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // Kích hoạt HTTP Strict Transport Security (bảo mật).
}

app.UseHttpsRedirection(); //Chuyển hướng HTTP sang HTTPS.
app.UseStaticFiles(); //Cho phép phục vụ các file tĩnh (CSS, JS, hình ảnh).

app.UseRouting(); //Bật định tuyến.

app.UseAuthentication(); //Kích hoạt xác thực.
app.UseAuthorization(); //Kích hoạt phân quyền.

app.MapStaticAssets();
/* chọn trang hiển thị đầu tiên khi chạy chương trình
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();*/

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

app.Run();
