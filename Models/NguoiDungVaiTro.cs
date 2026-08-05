using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("NguoiDungVaiTro")]
    public class NguoiDungVaiTro
    {
        [ForeignKey("CaNhan")]
        public int MaCaNhan { get; set; }

        [ForeignKey("VaiTro")]
        public int MaVaiTro { get; set; }

        public virtual CaNhan CaNhan { get; set; }
        public virtual VaiTro VaiTro { get; set; }
    }
}
