using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("CaNhan")]
    public class CaNhan
    {
        [Key]
        [Display(Name = "Mã cá nhân")]
        public int MaCaNhan { get; set; }

        [Required(ErrorMessage = "Họ tên thường dùng là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên không quá 100 ký tự")]
        [Display(Name = "Họ tên thường dùng")]
        public string HoTenThuongDung { get; set; }

        [Required(ErrorMessage = "Số CCCD là bắt buộc")]
        [StringLength(12, MinimumLength = 12, ErrorMessage = "CCCD phải có 12 số")]
        [RegularExpression(@"^[0-9]*$", ErrorMessage = "CCCD chỉ chứa số")]
        [Display(Name = "Số CCCD")]
        public string MaCCCD { get; set; }

        [Display(Name = "Ngày cấp")]
        [DataType(DataType.Date)]
        public DateTime? NgayCap { get; set; }

        [StringLength(100, ErrorMessage = "Nơi cấp không quá 100 ký tự")]
        [Display(Name = "Nơi cấp")]
        public string? NoiCap { get; set; }

        [StringLength(100, ErrorMessage = "Họ tên khai sinh không quá 100 ký tự")]
        [Display(Name = "Họ tên khai sinh")]
        public string? HoTenKhaiSinh { get; set; }

        [Required(ErrorMessage = "Ngày sinh là bắt buộc")]
        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        [StringLength(100, ErrorMessage = "Nơi sinh không quá 100 ký tự")]
        [Display(Name = "Nơi sinh")]
        public string? NoiSinh { get; set; }

        [StringLength(100, ErrorMessage = "Nguyên quán không quá 100 ký tự")]
        [Display(Name = "Nguyên quán")]
        public string? NguyenQuan { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không quá 255 ký tự")]
        [Display(Name = "Đăng ký thường trú")]
        public string? DangKyThuongTru { get; set; }

        [StringLength(255, ErrorMessage = "Địa chỉ không quá 255 ký tự")]
        [Display(Name = "Nơi ở hiện tại")]
        public string? NoiOHienTai { get; set; }

        [StringLength(50, ErrorMessage = "Dân tộc không quá 50 ký tự")]
        [Display(Name = "Dân tộc")]
        public string? DanToc { get; set; } = "Kinh";

        [StringLength(50, ErrorMessage = "Tôn giáo không quá 50 ký tự")]
        [Display(Name = "Tôn giáo")]
        public string? TonGiao { get; set; }

        [StringLength(100, ErrorMessage = "Nghề nghiệp không quá 100 ký tự")]
        [Display(Name = "Nghề nghiệp")]
        public string? NgheNghiep { get; set; }

        [Display(Name = "Ngày mất")]
        [DataType(DataType.Date)]
        public DateTime? NgayMat { get; set; }

        [Display(Name = "Ngày kết nạp Đảng")]
        [DataType(DataType.Date)]
        public DateTime? NgayKetNapDang { get; set; }

        [StringLength(100, ErrorMessage = "Nơi kết nạp không quá 100 ký tự")]
        [Display(Name = "Nơi kết nạp Đảng")]
        public string? NoiKetNapDang { get; set; }

        [Display(Name = "Ngày vào Đoàn")]
        [DataType(DataType.Date)]
        public DateTime? NgayVaoDoan { get; set; }

        [StringLength(100, ErrorMessage = "Nơi vào Đoàn không quá 100 ký tự")]
        [Display(Name = "Nơi vào Đoàn")]
        public string? NoiVaoDoan { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không quá 100 ký tự")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không quá 15 ký tự")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Required(ErrorMessage = "Giới tính là bắt buộc")]
        [StringLength(10, ErrorMessage = "Giới tính không quá 10 ký tự")]
        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [StringLength(50, ErrorMessage = "Trình độ không quá 50 ký tự")]
        [Display(Name = "Văn hóa phổ thông")]
        public string? VanHoaPhoThong { get; set; }

        [StringLength(50, ErrorMessage = "Học vị không quá 50 ký tự")]
        [Display(Name = "Học hàm/học vị")]
        public string? HocHamHocVi { get; set; }

        [StringLength(255, ErrorMessage = "Mật khẩu không quá 255 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string? MatKhau { get; set; }

        //
        [Display(Name = "Người tạo")]
        public int? CreatedBy { get; set; } // ID của Resident tạo ra nhân khẩu này
    }
}
