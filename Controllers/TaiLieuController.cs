using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLy.Controllers
{
    [Authorize]
    public class TaiLieuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<NguoiDung> _userManager;
        private readonly IWebHostEnvironment _environment;

        public TaiLieuController(ApplicationDbContext context, UserManager<NguoiDung> userManager, IWebHostEnvironment environment)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        }

        // GET: /TaiLieu/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var userRoles = await _userManager.GetRolesAsync(user);
            var userRole = userRoles.FirstOrDefault(); // Lấy vai trò chính của người dùng

            var taiLieus = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Include(t => t.PhongBan)
                .Include(t => t.NguoiTao)
                .ToListAsync();

            if (!userRoles.Contains("Admin"))
            {
                var permittedTaiLieus = new List<TaiLieu>();
                foreach (var taiLieu in taiLieus)
                {
                    if (await CheckPermissionAsync(taiLieu, user, userRole))
                    {
                        permittedTaiLieus.Add(taiLieu);
                    }
                }
                taiLieus = permittedTaiLieus;
            }

            return View(taiLieus);
        }

        private async Task<bool> CheckPermissionAsync(TaiLieu t, NguoiDung user, string userRole)
        {
            if (t.NguoiTao == null || t.LoaiTaiLieu == null) return false;

            var creatorRole = t.CapTaiLieu; // Lấy cấp tài liệu của tài liệu
            var sameDepartment = t.MaPhongBan == user.MaPhongBan;

            // Xác định thứ tự cấp (Admin > GiamDoc > TruongPhong > NhanVien)
            var roleHierarchy = new Dictionary<string, int>
            {
                { "GiamDoc", 3 },
                { "TruongPhong", 2 },
                { "NhanVien", 1 }
            };
            var userLevel = roleHierarchy.ContainsKey(userRole) ? roleHierarchy[userRole] : 0;
            var creatorLevel = roleHierarchy.ContainsKey(creatorRole) ? roleHierarchy[creatorRole] : 0;

            // Quy tắc:
            // - Cấp dưới không xem được cấp trên
            // - Cùng cấp nhưng khác phòng ban chỉ xem được "Chung"
            // - Xem được "Chung" và tài liệu cùng cấp + cùng phòng ban
            if (t.LoaiTaiLieu.TenLoai == "Chung")
            {
                return userLevel >= creatorLevel; // Cấp bằng hoặc cao hơn có thể xem
            }
            else if (t.LoaiTaiLieu.TenLoai == "Riêng")
            {
                return userLevel >= creatorLevel && sameDepartment; // Cùng cấp và cùng phòng ban
            }

            return false;
        }

        // GET: /TaiLieu/Upload
        [HttpGet]
        [Authorize(Roles = "Admin,TruongPhong")]
        public async Task<IActionResult> Upload()
        {
            try
            {
                var loaiTaiLieus = await _context.LoaiTaiLieus.ToListAsync();
                if (loaiTaiLieus == null || !loaiTaiLieus.Any())
                {
                    ViewBag.LoaiTaiLieus = new List<LoaiTaiLieu>
                    {
                        new LoaiTaiLieu { Id = 1, TenLoai = "Chung" },
                        new LoaiTaiLieu { Id = 2, TenLoai = "Riêng" }
                    };
                    ViewBag.Message = "Danh sách loại tài liệu chưa được khởi tạo. Vui lòng kiểm tra database.";
                }
                else
                {
                    ViewBag.LoaiTaiLieus = loaiTaiLieus;
                }

                // Thêm danh sách cấp tài liệu
                ViewBag.CapTaiLieus = new List<string> { "NhanVien", "TruongPhong", "GiamDoc" };
            }
            catch (Exception ex)
            {
                ViewBag.LoaiTaiLieus = new List<LoaiTaiLieu>
                {
                    new LoaiTaiLieu { Id = 1, TenLoai = "Chung" },
                    new LoaiTaiLieu { Id = 2, TenLoai = "Riêng" }
                };
                ViewBag.Message = $"Lỗi khi tải loại tài liệu: {ex.Message}. Sử dụng dữ liệu mẫu.";
                ViewBag.CapTaiLieus = new List<string> { "NhanVien", "TruongPhong", "GiamDoc" };
            }
            return View();
        }

        // POST: /TaiLieu/Upload
        [HttpPost]
        [Authorize(Roles = "Admin,TruongPhong")]
        public async Task<IActionResult> Upload(IFormFile file, string tieuDe, int loaiTaiLieuId, string capTaiLieu)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("file", "Vui lòng chọn file để upload.");
            }

            if (string.IsNullOrEmpty(tieuDe))
            {
                ModelState.AddModelError("tieuDe", "Tiêu đề không được để trống.");
            }

            var loaiTaiLieu = await _context.LoaiTaiLieus.FindAsync(loaiTaiLieuId);
            if (loaiTaiLieu == null || (loaiTaiLieu.TenLoai != "Chung" && loaiTaiLieu.TenLoai != "Riêng"))
            {
                ModelState.AddModelError("loaiTaiLieuId", "Loại tài liệu không hợp lệ.");
            }

            if (string.IsNullOrEmpty(capTaiLieu) || !new List<string> { "NhanVien", "TruongPhong", "GiamDoc" }.Contains(capTaiLieu))
            {
                ModelState.AddModelError("capTaiLieu", "Cấp tài liệu không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.LoaiTaiLieus = await _context.LoaiTaiLieus.ToListAsync() ?? new List<LoaiTaiLieu>
                {
                    new LoaiTaiLieu { Id = 1, TenLoai = "Chung" },
                    new LoaiTaiLieu { Id = 2, TenLoai = "Riêng" }
                };
                ViewBag.CapTaiLieus = new List<string> { "NhanVien", "TruongPhong", "GiamDoc" };
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var taiLieu = new TaiLieu
            {
                TieuDe = tieuDe,
                NoiDung = fileName,
                NgayTao = DateTime.UtcNow,
                LoaiTaiLieuId = loaiTaiLieuId,
                MaPhongBan = user.MaPhongBan,
                NguoiTaoId = user.Id,
                CapTaiLieu = capTaiLieu // Gán cấp tài liệu
            };

            _context.TaiLieus.Add(taiLieu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tài liệu đã được upload thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /TaiLieu/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var taiLieu = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Include(t => t.PhongBan)
                .Include(t => t.NguoiTao)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (taiLieu == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);
            var userRole = userRoles.FirstOrDefault();

            if (!userRoles.Contains("Admin"))
            {
                if (!await CheckPermissionAsync(taiLieu, user, userRole))
                {
                    return Forbid();
                }
            }

            return View(taiLieu);
        }

        // GET: /TaiLieu/Download/5
        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var taiLieu = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Include(t => t.NguoiTao)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (taiLieu == null || string.IsNullOrEmpty(taiLieu.NoiDung))
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var userRoles = await _userManager.GetRolesAsync(user);
            var userRole = userRoles.FirstOrDefault();

            if (!userRoles.Contains("Admin"))
            {
                if (!await CheckPermissionAsync(taiLieu, user, userRole))
                {
                    return Forbid();
                }
            }

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", taiLieu.NoiDung);
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/octet-stream", $"{taiLieu.TieuDe}{Path.GetExtension(taiLieu.NoiDung)}");

        }

        // GET: TaiLieu/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var taiLieu = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Include(t => t.PhongBan)
                .Include(t => t.NguoiTao)
                .FirstOrDefaultAsync(t => t.Id == id);


            if (taiLieu == null)
                return NotFound();

            return View(taiLieu);
        }

        // POST: TaiLieu/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var taiLieu = await _context.TaiLieus.FindAsync(id);
            if (taiLieu == null)
                return NotFound();

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", taiLieu.NoiDung);
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }

            _context.TaiLieus.Remove(taiLieu);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa tài liệu thành công.";
            return RedirectToAction(nameof(Index));
        }

        /*
        // GET: TaiLieu/Edit/5
        [Authorize(Roles = "Admin,TruongPhong")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var taiLieu = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Include(t => t.PhongBan)
                .Include(t => t.NguoiTao)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (taiLieu == null)
                return NotFound();

            if (!CanEditTaiLieu(taiLieu))
                return Forbid();

            ViewBag.LoaiTaiLieuId = new SelectList(_context.LoaiTaiLieus, "Id", "TenLoai", taiLieu.LoaiTaiLieuId);
            ViewBag.MaPhongBan = new SelectList(_context.PhongBans, "MaPhongBan", "TenPhongBan", taiLieu.MaPhongBan);

            return View(taiLieu);
        }

        // POST: TaiLieu/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,TruongPhong")]
        public async Task<IActionResult> Edit(int id, TaiLieu taiLieu, IFormFile file)
        {
            if (id != taiLieu.Id)
                return NotFound();

            var taiLieuDb = await _context.TaiLieus
                .Include(t => t.PhongBan)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (taiLieuDb == null)
                return NotFound();

            if (!CanEditTaiLieu(taiLieuDb))
                return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    taiLieuDb.TieuDe = taiLieu.TieuDe;
                    taiLieuDb.LoaiTaiLieuId = taiLieu.LoaiTaiLieuId;

                    if (User.IsInRole("Admin"))
                    {
                        taiLieuDb.MaPhongBan = taiLieu.MaPhongBan;
                    }

                    if (file != null && file.Length > 0)
                    {
                        var oldFilePath = Path.Combine(_environment.WebRootPath, "uploads", taiLieuDb.NoiDung);
                        if (System.IO.File.Exists(oldFilePath))
                            System.IO.File.Delete(oldFilePath);

                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(_environment.WebRootPath, "uploads", fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        taiLieuDb.NoiDung = fileName;
                    }

                    _context.Update(taiLieuDb);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Cập nhật tài liệu thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TaiLieuExists(taiLieu.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            ViewBag.LoaiTaiLieuId = new SelectList(_context.LoaiTaiLieus, "Id", "TenLoai", taiLieu.LoaiTaiLieuId);
            ViewBag.MaPhongBan = new SelectList(_context.PhongBans, "MaPhongBan", "TenPhongBan", taiLieu.MaPhongBan);

            return View(taiLieuDb);
        }

        private bool CanEditTaiLieu(TaiLieu taiLieu)
        {
            if (User.IsInRole("Admin"))
                return true;

            if (User.IsInRole("TruongPhong"))
            {
                var maPhongBan = User.Claims.FirstOrDefault(c => c.Type == "MaPhongBan")?.Value;
                if (string.IsNullOrEmpty(maPhongBan) || string.IsNullOrEmpty(taiLieu.MaPhongBan))
                    return false;

                return string.Equals(taiLieu.MaPhongBan.Trim(), maPhongBan.Trim(), StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        private bool TaiLieuExists(int id)
        {
            return _context.TaiLieus.Any(e => e.Id == id);
        }
        */


    }
}