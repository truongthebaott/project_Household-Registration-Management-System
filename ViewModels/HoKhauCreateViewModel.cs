using Microsoft.AspNetCore.Mvc.Rendering;
using WebDemo.Models;

namespace WebDemo.ViewModels
{
    public class HoKhauCreateViewModel
    {
        public HoKhau HoKhau { get; set; }
        public IEnumerable<SelectListItem>? LoaiHoGiaDinhList { get; set; }
        public List<ThanhVienViewModel> ThanhVien { get; set; } = new List<ThanhVienViewModel>();

        public class ThanhVienViewModel
        {
            public int MaCaNhan { get; set; }
            public string HoTen { get; set; }
            public string VaiTro { get; set; }
            public bool IsSelected { get; set; }
        }

    }
}
