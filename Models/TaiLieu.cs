using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class TaiLieu
    {
        public int Id { get; set; }
        [Required]
        public string TieuDe { get; set; }
        [Required]
        public string NoiDung { get; set; } // Đường dẫn file
        public DateTime NgayTao { get; set; }
        [Required]
        public int LoaiTaiLieuId { get; set; }
        [Required]
        public string MaPhongBan { get; set; }
        [Required]
        public string NguoiTaoId { get; set; }
        // Thêm trường CapTaiLieu
        [Required]
        public string CapTaiLieu { get; set; } // Giá trị:  "GiamDoc", "TruongPhong", "NhanVien"

        public LoaiTaiLieu LoaiTaiLieu { get; set; }
        public PhongBan PhongBan { get; set; }
        public NguoiDung NguoiTao { get; set; }
    }
}