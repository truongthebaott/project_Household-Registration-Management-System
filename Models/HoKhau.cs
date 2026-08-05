using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
namespace WebDemo.Models
{
    public class HoKhau
    {
        [Key]
        [Display(Name = "Mã số hộ khẩu")]
        [Required(ErrorMessage = "Mã số hộ khẩu là bắt buộc")]
        public string MaSoHoKhau { get; set; }

        [Display(Name = "Tỉnh/Thành phố")]
        [Required(ErrorMessage = "Tỉnh/Thành phố là bắt buộc")]
        public string? TinhThanh { get; set; }

        [Display(Name = "Quận/Huyện")]
        [Required(ErrorMessage = "Quận/Huyện là bắt buộc")]
        public string? QuanHuyen { get; set; }

        [Display(Name = "Phường/Xã")]
        //[Required(ErrorMessage = "Phường/Xã là bắt buộc")]
        public string? PhuongXa { get; set; }

        [Display(Name = "Địa chỉ cụ thể")]
        [Required(ErrorMessage = "Địa chỉ cụ thể là bắt buộc")]
        public string? DiaChiCuThe { get; set; }

        [Display(Name = "Loại hộ")]
        public int? MaLoaiHo { get; set; }

        [ForeignKey("MaLoaiHo")]
        public virtual LoaiHoGiaDinh? LoaiHoGiaDinh { get; set; }

        [Display(Name = "Gia đình văn hóa")]
        public bool GiaDinhVanHoa { get; set; } = false;

        [Display(Name = "Gia đình có công")]
        public bool GiaDinhCoCong { get; set; } = false;

        [Display(Name = "Hộ kinh doanh")]
        public bool HoKinhDoanh { get; set; } = false;

        [Display(Name = "Xuất khẩu lao động")]
        public bool XuatKhauLaoDong { get; set; } = false;

    }
}
