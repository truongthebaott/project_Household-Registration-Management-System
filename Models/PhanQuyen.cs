using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("PhanQuyen")]
    public class PhanQuyen
    {
        [ForeignKey("VaiTro")]
        public int MaVaiTro { get; set; }

        [ForeignKey("ChucNang")]
        public int MaChucNang { get; set; }

        [Display(Name = "Có quyền")]
        public bool CoQuyen { get; set; } = true;

        public virtual VaiTro VaiTro { get; set; }
        public virtual ChucNang ChucNang { get; set; }
    }
}
