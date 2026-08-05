using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("BaoHiem")]
    public class BaoHiem
    {
        [Key]
        [Display(Name = "Mã bảo hiểm")]
        public int MaBaoHiem { get; set; }

        [Required(ErrorMessage = "Người được bảo hiểm là bắt buộc")]
        [Display(Name = "Người được bảo hiểm")]
        public int MaCaNhan { get; set; }

        [Required(ErrorMessage = "Loại bảo hiểm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Loại bảo hiểm không quá 100 ký tự")]
        [Display(Name = "Loại bảo hiểm")]
        public string LoaiBaoHiem { get; set; }

        [Required(ErrorMessage = "Số thẻ bảo hiểm là bắt buộc")]
        [StringLength(50, ErrorMessage = "Số thẻ không quá 50 ký tự")]
        [Display(Name = "Số thẻ bảo hiểm")]
        public string SoTheBaoHiem { get; set; }

        [Required(ErrorMessage = "Thời hạn đăng ký là bắt buộc")]
        [Range(1, 100, ErrorMessage = "Thời hạn phải từ 1 đến 100")]
        [Display(Name = "Thời hạn đăng ký")]
        public int ThoiHanDangKy { get; set; }

        [Required(ErrorMessage = "Đơn vị thời hạn là bắt buộc")]
        [Display(Name = "Đơn vị thời hạn")]
        public string DonViThoiHan { get; set; } = "Năm";

        [Required(ErrorMessage = "Nơi đăng ký là bắt buộc")]
        [StringLength(255, ErrorMessage = "Nơi đăng ký không quá 255 ký tự")]
        [Display(Name = "Nơi đăng ký")]
        public string NoiDangKy { get; set; }

        [Required(ErrorMessage = "Ngày đăng ký là bắt buộc")]
        [Display(Name = "Ngày đăng ký")]
        [DataType(DataType.Date)]
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        [Display(Name = "Ngày hết hạn")]
        [DataType(DataType.Date)]
        public DateTime NgayHetHan { get; set; }

        [Display(Name = "Ngày tạo")]
        [DataType(DataType.Date)]
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
