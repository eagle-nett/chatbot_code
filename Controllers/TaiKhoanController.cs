using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLy.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly SignInManager<NguoiDung> _signInManager;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration; 

        public TaiKhoanController(SignInManager<NguoiDung> signInManager, UserManager<NguoiDung> userManager, ApplicationDbContext context, IConfiguration configuration)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
            _configuration = configuration;
        }

        // GET: /TaiKhoan/DangNhap
        [HttpGet]
        public IActionResult DangNhap(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /TaiKhoan/DangNhap
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(string email, string password, bool rememberMe, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }

            ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
            return View();
        }

        // POST: /TaiKhoan/DangXuat
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /TaiKhoan/DangKy
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DangKy()
        {
            ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
            ViewBag.Roles = new[] { "GiamDoc", "TruongPhong", "NhanVien" };
            return View();
        }

        // POST: /TaiKhoan/DangKy
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DangKy(string email, string hoTen, string password, string maPhongBan, string role)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
                ViewBag.Roles = new[] { "GiamDoc", "TruongPhong", "NhanVien" };
                return View();
            }

            var user = new NguoiDung
            {
                UserName = email,
                Email = email,
                HoTen = hoTen,
                MaPhongBan = maPhongBan,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
            ViewBag.Roles = new[] { "GiamDoc", "TruongPhong", "NhanVien" };
            return View();
        }

        // GET: /TaiKhoan/DanhSach
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DanhSach()
        {
        // ẨN ADMIN KHỎI DANH SÁCHHHHHHHHHHHHHHHHHHHHH
            //var allUsers = await _userManager.Users
            //    .Include(u => u.PhongBan)
            //    .ToListAsync();

            //var users = new List<object>();

            //foreach (var user in allUsers)
            //{
            //    var roles = await _userManager.GetRolesAsync(user);
            //    if (roles.Contains("Admin"))
            //        continue; // Bỏ qua Admin không load ra danh sách

            //    users.Add(new
            //    {
            //        user.Id,
            //        user.UserName,
            //        user.HoTen,
            //        user.MaPhongBan,
            //        TenPhongBan = user.PhongBan != null ? user.PhongBan.TenPhongBan : "Chưa gán",
            //        Roles = roles
            //    });
            //}

            //ViewBag.Users = users;
            //return View();

         // HIỂN THỊ ADMIN TRONG DANH SÁCHHHHHHHHHHHH
            var users = await _userManager.Users
                .Include(u => u.PhongBan)
                .ToListAsync();

            var userList = new List<dynamic>();

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                userList.Add(new
                {
                    u.Id,
                    u.UserName,
                    u.HoTen,
                    u.MaPhongBan,
                    TenPhongBan = u.PhongBan != null ? u.PhongBan.TenPhongBan : "Chưa gán",
                    Roles = roles
                });
            }

            ViewBag.Users = userList;
            return View();
        }


        // GET: /TaiKhoan/ChinhSua/{id}
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChinhSua(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new
            {
                Id = user.Id,
                Email = user.Email,
                HoTen = user.HoTen,
                MaPhongBan = user.MaPhongBan,
                Roles = await _userManager.GetRolesAsync(user)
            };

            ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
            ViewBag.Roles = new[] { "Admin", "GiamDoc", "TruongPhong", "NhanVien" };
            return View(model);
        }

        // POST: /TaiKhoan/ChinhSua/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChinhSua(string id, string email, string hoTen, string maPhongBan, string role, string password = null)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
                ViewBag.Roles = new[] { "Admin", "GiamDoc", "TruongPhong", "NhanVien" };
                return View(new { Id = id, Email = email, HoTen = hoTen, MaPhongBan = maPhongBan, Roles = new[] { role } });
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.Email = email;
            user.UserName = email;
            user.HoTen = hoTen;
            user.MaPhongBan = maPhongBan;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                // Xóa tất cả vai trò hiện tại và gán vai trò mới
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, role);

                // Nếu có mật khẩu mới, cập nhật mật khẩu
                if (!string.IsNullOrEmpty(password))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    await _userManager.ResetPasswordAsync(user, token, password);
                }

                return RedirectToAction("DanhSach");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.PhongBans = await _context.PhongBans.ToListAsync();
            ViewBag.Roles = new[] { "Admin", "GiamDoc", "TruongPhong", "NhanVien" };
            return View(new { Id = id, Email = email, HoTen = hoTen, MaPhongBan = maPhongBan, Roles = new[] { role } });
        }

        //// GET: /TaiKhoan/Xoa/{id} (có thể xóa Admin)
        //[HttpGet]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Xoa(string id)
        //{
        //    var user = await _userManager.FindByIdAsync(id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    var model = new
        //    {
        //        Id = user.Id,
        //        Email = user.Email,
        //        HoTen = user.HoTen
        //    };

        //    return View(model);
        //}

        // GET: /TaiKhoan/Xoa/{id}
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = roles.Contains("Admin");

            var model = new XoaTaiKhoanViewModel
            {
                Id = user.Id,
                Email = user.Email,
                HoTen = user.HoTen,
                IsAdmin = isAdmin
            };

            return View(model);
        }


        //// POST: /TaiKhoan/Xoa/{id} (chưa đặt mã xác thực xóa admin)
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //[Authorize(Roles = "Admin")]
        //public async Task<IActionResult> Xoa(string id, string confirm)
        //{
        //    var user = await _userManager.FindByIdAsync(id);
        //    if (user == null)
        //    {
        //        return NotFound();
        //    }

        //    var roles = await _userManager.GetRolesAsync(user);

        //    if (roles.Contains("Admin"))
        //    {
        //        // Tìm tất cả Admins
        //        var allAdmins = await _userManager.GetUsersInRoleAsync("Admin");

        //        if (allAdmins.Count <= 1)
        //        {
        //            TempData["Error"] = "Phải còn ít nhất 1 Admin trong hệ thống. Không thể xóa Admin cuối cùng!";
        //            return RedirectToAction("DanhSach");
        //        }

        //     // KO CHO PHÉP XÓA BẤT KỲ ADMIN NÀOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOOO
        //        //TempData["Error"] = "Không thể xóa tài khoản Admin!";
        //        //return RedirectToAction("DanhSach"); 
        //    }

        //    var result = await _userManager.DeleteAsync(user);
        //    if (result.Succeeded)
        //    {
        //        TempData["Success"] = "Xóa tài khoản thành công.";
        //        return RedirectToAction("DanhSach");
        //    }

        //    foreach (var error in result.Errors)
        //    {
        //        ModelState.AddModelError(string.Empty, error.Description);
        //    }

        //    return View(new { Id = user.Id, Email = user.Email, HoTen = user.HoTen });
        //}

        // POST: /TaiKhoan/Xoa/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Xoa(string id, XoaTaiKhoanViewModel viewModel)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            bool isAdmin = roles.Contains("Admin");

            if (isAdmin)
            {
                // Tìm tất cả Admins
                var allAdmins = await _userManager.GetUsersInRoleAsync("Admin");

                if (allAdmins.Count <= 1)
                {
                    TempData["Error"] = "Phải còn ít nhất 1 Admin trong hệ thống. Không thể xóa Admin cuối cùng!";
                    return RedirectToAction("DanhSach");
                }

                // BẮT NHẬP MÃ BẢO MẬT NẾU LÀ ADMIN
                //if (string.IsNullOrEmpty(model.SecurityCode) || model.SecurityCode != "5202 <-")
                var securityCode = _configuration["SecuritySettings:AdminDeleteCode"];
                if (viewModel.SecurityCode != securityCode)
                {
                    ModelState.AddModelError("SecurityCode", "Mã bảo mật không đúng. Vui lòng nhập đúng để xóa Admin.");

                    // Load lại view model để hiển thị lại view
                    viewModel.Email = user.Email;
                    viewModel.HoTen = user.HoTen;
                    viewModel.IsAdmin = true;

                    return View(viewModel);
                }
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "Xóa tài khoản thành công.";
                return RedirectToAction("DanhSach");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            // Trường hợp lỗi, trả về View kèm dữ liệu
            viewModel.Email = user.Email;
            viewModel.HoTen = user.HoTen;
            viewModel.IsAdmin = isAdmin;

            return View(viewModel);
        }



        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}