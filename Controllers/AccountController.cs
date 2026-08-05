using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using WebDemo.Data;
using WebDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace WebDemo.Controllers
{
     
    public class AccountController : Controller
    {
        private readonly QuanLyHoKhauDbContext _context; // dùng để làm việc với cơ sở dữ liệu thông qua Entity Framework Core (EF Core).
        //Khai báo một biến để dùng thao tác dữ liệu

       
        public AccountController(QuanLyHoKhauDbContext context)
        {
            _context = context; // Dependency Injection: ASP.NET Core tự động cung cấp QuanLyHoKhauDbContext vào constructor nếu bạn đã đăng ký trong Program.cs
            //Biến _context này sẽ được dùng để truy xuất cơ sở dữ liệu
            
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost] //Xử lý khi người dùng nhấn nút "Đăng nhập" từ form
        [ValidateAntiForgeryToken] //Bảo vệ khỏi tấn công CSRF
        public async Task<IActionResult> Login(LoginModel model /* Dữ liệu form gửi lên (email, password, rememberMe) */, string returnUrl = null /*URL cần chuyển đến sau khi đăng nhập thành công*/ )
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid) //Nếu dữ liệu từ form đúng định dạng (có email, mật khẩu...) thì tiếp tục xử lý.
            {
                // Tìm người dùng bằng email
                var user = await _context.CaNhan //Tìm người dùng theo Email trong bảng CaNhan.
                    .FirstOrDefaultAsync(u => u.Email == model.Email); // có thì sẽ trả về Email, ko có thì trả về null

                if (user == null) // nếu null
                {
                    ModelState.AddModelError(string.Empty, "Email không tồn tại"); // hiển thị thông báo 
                    return View(model);
                }

                if (user.MatKhau != model.Password) // có người dùng nhưng mật khẩu sai 
                {
                    ModelState.AddModelError(string.Empty, "Mật khẩu không chính xác"); // hiển thị thông báo 
                    return View(model);
                }

                // Tạo claims cho người dùng
                var claims = new List<Claim> // Claim để lưu thông tin người dùng
    {                             // cấu tạo (tên + giá trị)
        new Claim(ClaimTypes.Name, user.HoTenThuongDung),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim("MaCaNhan", user.MaCaNhan.ToString())
    };

                // Lấy danh sách vai trò của người dùng
                var userRoles = await (from ur in _context.NguoiDungVaiTro
                                       join r in _context.VaiTro on ur.MaVaiTro equals r.MaVaiTro
                                       where ur.MaCaNhan == user.MaCaNhan
                                       select r.TenVaiTro)
                                      .ToListAsync();

                // Thêm roles vào claims
                foreach (var role in userRoles)//Duyệt qua danh sách vai trò (userRoles) của người dùng
                {
                    claims.Add(new Claim(ClaimTypes.Role, role)); //rồi thêm từng vai trò vào danh sách claims dưới dạng ClaimTypes.Role
                }

                var claimsIdentity = new ClaimsIdentity( //Tạo một danh tính người dùng (Identity) dựa trên danh sách claims đã tạo trước đó.
                    claims, CookieAuthenticationDefaults.AuthenticationScheme); //Dùng CookieAuthenticationDefaults.AuthenticationScheme để xác định hệ thống xác thực bằng Cookie.

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl); // quay về trang trc đó
                }
                else
                {
                    return RedirectToAction("Index", "Home"); // quay lại trang chủ
                }
            }
            return View(model); // trả về views 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account"); // sau đăng xuất trở về trạng thái login
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid) // kiểm tra hợp lệ dữ liệu
            {
                return View(model);
            }

            // Lấy thông tin người dùng hiện tại
            var userId = int.Parse(User.FindFirst("MaCaNhan").Value); // Lấy mã cá nhân từ claims dữ liệu người dùng đăng nhập
            var user = await _context.CaNhan.FindAsync(userId);//Dùng FindAsync để lấy thông tin người dùng từ bảng CaNhan thông qua khóa chính userId

            if (user == null) // nếu null
            {
                return NotFound();
            }

            // Kiểm tra mật khẩu cũ
            if (user.MatKhau != model.OldPassword)// mật khẩu hiện tại trong DB so với mật khẩu cũ ng dùng đã nhập 
            {
                ModelState.AddModelError(string.Empty, "Mật khẩu hiện tại không chính xác");
                return View(model);
            }

            // Cập nhật mật khẩu mới
            user.MatKhau = model.NewPassword; // mật khẩu mới cho user
            _context.Update(user);// đánh dấu user đã đổi mật khẩu
            await _context.SaveChangesAsync(); // lưu thay đổi vào DB

            // Đăng xuất và yêu cầu đăng nhập lại
            await HttpContext.SignOutAsync(); // xóa cookies đăng xuất 
            return RedirectToAction("Login", new { message = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại." }); // chuyển về trang đăng nhập
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (ModelState.IsValid)// Kiểm tra dữ liệu từ form có hợp lệ không 
            {
                // Kiểm tra email đã tồn tại chưa
                if (await _context.CaNhan.AnyAsync(u => u.Email == model.Email))// truy vấn bảng CaNhan kiểm tra thỏa điều kiện 
                {                                      // điều kiện: email trong DB trùng với email người dùng nhập
                    ModelState.AddModelError(string.Empty, "Email đã được sử dụng");
                    return View(model);
                }

                // Tạo user mới
                var user = new CaNhan
                {
                    HoTenThuongDung = model.HoTen,
                    NgaySinh = model.NgaySinh,
                    GioiTinh = model.GioiTinh,
                    MaCCCD = model.MaCCCD,
                    Email = model.Email,
                    MatKhau = model.Password
                };

                _context.CaNhan.Add(user); // thêm mới user
                await _context.SaveChangesAsync(); // lưu vào DB

                // Gán vai trò mặc định là "Resident"
                var defaultRole = await _context.VaiTro
                    .FirstOrDefaultAsync(r => r.TenVaiTro == "Resident"); //Tìm vai trò mặc định có tên là "Resident" trong bảng VaiTro và gán vào biến defaultRole.
                                         // điều kiện: Tên vai trò là Resident
                if (defaultRole != null) // kiểm tra defaultRole = vai trò Resident có tồn tại không 
                {
                    _context.NguoiDungVaiTro.Add(new NguoiDungVaiTro // Thêm một dữ liệu mới vào bảng NguoiDungVaiTro
                    {
                        MaCaNhan = user.MaCaNhan, // ID
                        MaVaiTro = defaultRole.MaVaiTro // ID
                    });
                    await _context.SaveChangesAsync(); // sau đó lưu 
                }

                // Tự động đăng nhập sau khi đăng ký
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.HoTenThuongDung),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim("MaCaNhan", user.MaCaNhan.ToString()),
                    new Claim(ClaimTypes.Role, "Resident") // Thêm role mặc định là Resident
                };

                var claimsIdentity = new ClaimsIdentity( // tạo danh tính
                    claims, CookieAuthenticationDefaults.AuthenticationScheme); // xác thực = cookies

                await HttpContext.SignInAsync( // Đăng nhập người dùng bằng cookie authentication
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity)); // nhớ là đã đăng nhập

                return RedirectToAction("Index", "Home"); // sau khi đăng kí xong chuyển đến trang chủ 
            }

            return View(model); // model không hợp lệ thì trả về view với dữ liệu cũ để hiển thị lại lỗi.
        }
    }
}
