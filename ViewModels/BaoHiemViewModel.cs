namespace WebDemo.ViewModels
{
    public class BaoHiemViewModel
    {
        public int MaBaoHiem { get; set; }
        public int MaCaNhan { get; set; }
        public string HoTenThuongDung { get; set; } // Thêm trường này để hiển thị
        public string LoaiBaoHiem { get; set; }
        public string SoTheBaoHiem { get; set; }
        public DateTime NgayDangKy { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int ThoiHanDangKy { get; set; }
        public string DonViThoiHan { get; set; }
        public string NoiDangKy { get; set; }
    }
}
