using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLy.Models;

namespace QuanLy.Data
{
    public static class DbInitializer
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<NguoiDung>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // 1. Tạo các vai trò nếu chưa có
            string[] roles = { "Admin", "GiamDoc", "TruongPhong", "NhanVien" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Thêm phòng ban mẫu nếu chưa có
            var phongBans = new[]
            {
                new PhongBan { MaPhongBan = "KT", TenPhongBan = "Kế Toán" },
                new PhongBan { MaPhongBan = "IT", TenPhongBan = "Công Nghệ Thông Tin" },
                new PhongBan { MaPhongBan = "KD", TenPhongBan = "Kinh Doanh" },
                new PhongBan { MaPhongBan = "NS", TenPhongBan = "Nhân Sự" },
                new PhongBan { MaPhongBan = "XNK", TenPhongBan = "Xuất Nhập Khẩu" },
                new PhongBan { MaPhongBan = "MH", TenPhongBan = "Mua Hàng" },
                new PhongBan { MaPhongBan = "KTH", TenPhongBan = "Kỹ Thuật" },
                new PhongBan { MaPhongBan = "KH", TenPhongBan = "Kế Hoạch" },
                new PhongBan { MaPhongBan = "VPX", TenPhongBan = "Văn Phòng Xưởng" },
                new PhongBan { MaPhongBan = "GC", TenPhongBan = "Gia Công" },
                new PhongBan { MaPhongBan = "BT", TenPhongBan = "Bảo Trì" },
                new PhongBan { MaPhongBan = "KHO", TenPhongBan = "Kho" }
            };

            foreach (var phongBan in phongBans)
            {
                if (!await context.PhongBans.AnyAsync(p => p.MaPhongBan == phongBan.MaPhongBan))
                {
                    context.PhongBans.Add(phongBan);
                }
            }

            // 3. Thêm loại tài liệu mẫu nếu chưa có
            var loaiTaiLieus = new[]
            {
                new LoaiTaiLieu { TenLoai = "Chung" },
                new LoaiTaiLieu { TenLoai = "Riêng" }
            };

            foreach (var loai in loaiTaiLieus)
            {
                if (!await context.LoaiTaiLieus.AnyAsync(l => l.TenLoai == loai.TenLoai))
                {
                    context.LoaiTaiLieus.Add(loai);
                }
            }

            await context.SaveChangesAsync();

            // 4. Tạo tài khoản Admin mặc định nếu chưa có
            var adminEmail = "admin@quanly.com";
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin == null)
            {
                var newAdmin = new NguoiDung
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    HoTen = "Admin Hệ Thống",
                    MaPhongBan = "IT"
                };

                var result = await userManager.CreateAsync(newAdmin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}