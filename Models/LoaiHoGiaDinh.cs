using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDemo.Models
{
    [Table("LoaiHoGiaDinh")]
    public class LoaiHoGiaDinh
    {
        [Key]
        [Column("MaLoaiHo")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaLoaiHo { get; set; }

        [Required]
        [Column("TenLoaiHo")]
        [StringLength(255)]
        public string TenLoaiHo { get; set; }

        [Column("NgayTao")]
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
