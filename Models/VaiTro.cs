using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("VaiTro")]
    public class VaiTro
    {
        [Key]
        [Display(Name = "Mã vai trò")]
        public int MaVaiTro { get; set; }

        [Required(ErrorMessage = "Tên vai trò là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên vai trò không quá 50 ký tự")]
        [Display(Name = "Tên vai trò")]
        public string TenVaiTro { get; set; }

        [StringLength(255, ErrorMessage = "Mô tả không quá 255 ký tự")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

    }
}
