using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class NguoiDung : IdentityUser
    {
        public string HoTen { get; set; }

        // Liên kết đến phòng ban
        public string? MaPhongBan { get; set; }

        [ForeignKey("MaPhongBan")]
        public virtual PhongBan? PhongBan { get; set; }
    }
}
