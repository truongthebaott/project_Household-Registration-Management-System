using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("ChucNang")]
    public class ChucNang
    {
        [Key]
        [Display(Name = "Mã chức năng")]
        public int MaChucNang { get; set; }

        [Required(ErrorMessage = "Tên chức năng là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên chức năng không quá 100 ký tự")]
        [Display(Name = "Tên chức năng")]
        public string TenChucNang { get; set; }

        [StringLength(255, ErrorMessage = "Mô tả không quá 255 ký tự")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Required(ErrorMessage = "Tên controller là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên controller không quá 100 ký tự")]
        [Display(Name = "Tên Controller")]
        public string TenController { get; set; }

        [Required(ErrorMessage = "Tên action là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên action không quá 100 ký tự")]
        [Display(Name = "Tên Action")]
        public string TenAction { get; set; }
    }
}
