using WebDemo.Models;

namespace WebDemo.ViewModels
{
    public class SearchResultViewModel
    {
        public string SearchString { get; set; }
        public List<SearchResultItem> Items { get; set; } = new List<SearchResultItem>();
    }
    public class SearchResultItem
    {
        public int MaCaNhan { get; set; }
        public string HoTen { get; set; }
        public string CCCD { get; set; }
        public string MaSoHoKhau { get; set; }
        public string DiaChi { get; set; }
       
    }

    public class ResidentDetailViewModel
    {
        
        public CaNhan CaNhan { get; set; }
        public ThanhVienHoKhau ThanhVienHoKhau { get; set; }
        public HoKhau HoKhau { get; set; }
        public List<ThanhVienHoKhau> CacThanhVien { get; set; } = new List<ThanhVienHoKhau>();
            
    }

  
}
