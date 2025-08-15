using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class LoaiTaiLieu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TenLoai { get; set; } // "Chung", "Rieng"
    }
}
