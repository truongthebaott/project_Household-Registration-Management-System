namespace WebDemo.ViewModels
{
    public class UserRoleViewModel
    {   /*
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public bool IsSelected { get; set; }
        */

        public int MaCaNhan { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public List<RoleSelectionViewModel> Roles { get; set; }
    }

    public class RoleSelectionViewModel
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public bool IsSelected { get; set; }
    }
}
