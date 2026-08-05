using WebDemo.Models;

namespace WebDemo.ViewModels
{
    public class PermissionViewModel
    {
  
        public int SelectedRoleId { get; set; }
        public string SelectedRoleName { get; set; }
        public List<VaiTro> Roles { get; set; }
        public List<PermissionSelectionViewModel> Permissions { get; set; }
    }

    public class PermissionSelectionViewModel
    {
        public int MaChucNang { get; set; }
        public string TenChucNang { get; set; }
        public string MoTa { get; set; }
        public bool IsSelected { get; set; }
    }
}
