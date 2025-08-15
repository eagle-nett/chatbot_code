using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class PhongBan
    {
        [Key]
        public string MaPhongBan { get; set; }

        [Required]
        public string TenPhongBan { get; set; }

        public virtual ICollection<NguoiDung> NguoiDungs { get; set; }
    }
}
