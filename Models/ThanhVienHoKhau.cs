using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebDemo.Models
{
    public class ThanhVienHoKhau
    {
        [Required]
        public string? MaSoHoKhau { get; set; }

        [Required]
        public int MaCaNhan { get; set; }

        [Required]
        [StringLength(50)]
        public string? VaiTro { get; set; } // "Chủ hộ", "Thành viên",...

        [ForeignKey("MaSoHoKhau")]
        public virtual HoKhau HoKhau { get; set; }

        [ForeignKey("MaCaNhan")]
        public virtual CaNhan CaNhan { get; set; }
    }
}
