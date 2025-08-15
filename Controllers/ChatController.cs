using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLy.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IOpenAIService _openAI;
        private readonly IDocumentReaderService _docReader;


        public ChatController(ApplicationDbContext context, IOpenAIService openAI, IDocumentReaderService docReader)
        {
            _context = context;
            _openAI = openAI;
            _docReader = docReader;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatRequestModel request)
        {
            var question = request.Question?.Trim();
            if (string.IsNullOrEmpty(question))
                return Json(new { answer = "❌ Vui lòng nhập câu hỏi." });

            var user = await _context.Users
                .Include(u => u.PhongBan)
                .FirstOrDefaultAsync(u => u.UserName == User.Identity.Name);

            if (user == null)
                return Json(new { answer = "❌ Không xác định được người dùng." });

            var roles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                .ToListAsync();

            var capDuocXem = new List<string>();
            if (roles.Contains("GiamDoc")) capDuocXem.AddRange(new[] { "GiamDoc", "TruongPhong", "NhanVien" });
            else if (roles.Contains("TruongPhong")) capDuocXem.AddRange(new[] { "TruongPhong", "NhanVien" });
            else capDuocXem.Add("NhanVien");

            var taiLieus = await _context.TaiLieus
                .Include(t => t.LoaiTaiLieu)
                .Where(t =>
                    (t.LoaiTaiLieu.TenLoai == "Chung" && capDuocXem.Contains(t.CapTaiLieu))
                    ||
                    (t.LoaiTaiLieu.TenLoai == "Rieng" && capDuocXem.Contains(t.CapTaiLieu) && t.MaPhongBan == user.MaPhongBan)
                ).ToListAsync();

            var contextText = new StringBuilder();
            foreach (var t in taiLieus)
            {
                var textContent = t.NoiDung;
                if (textContent.EndsWith(".pdf"))
                {
                    var readContent = _docReader.ReadPdf(textContent);
                    contextText.AppendLine($"[DEBUG đọc pdf] path={textContent}, content={readContent}");
                    textContent = readContent;
                }
                else if (textContent.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    textContent = _docReader.ReadExcel(textContent);
                else if (textContent.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                    textContent = _docReader.ReadWord(textContent);

                contextText.AppendLine($"Tiêu đề: {t.TieuDe}, Nội dung: {textContent}");
            }

            var answer = await _openAI.AskAsync(question, contextText.ToString());
            return Json(new { answer });
        }
    }

    public class ChatRequestModel
    {
        public string Question { get; set; }
    }
}
