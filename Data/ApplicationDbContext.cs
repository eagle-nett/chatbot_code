using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLy.Models;

namespace QuanLy.Data
{
    public class ApplicationDbContext : IdentityDbContext<NguoiDung>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<PhongBan> PhongBans { get; set; }
        public DbSet<TaiLieu> TaiLieus { get; set; }
        public DbSet<LoaiTaiLieu> LoaiTaiLieus { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<PhongBan>()
                .HasKey(p => p.MaPhongBan);

            builder.Entity<NguoiDung>()
                .HasOne(u => u.PhongBan)
                .WithMany(p => p.NguoiDungs)
                .HasForeignKey(u => u.MaPhongBan);

            builder.Entity<TaiLieu>()
                .HasOne(t => t.PhongBan)
                .WithMany()
                .HasForeignKey(t => t.MaPhongBan)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TaiLieu>()
                .HasOne(t => t.NguoiTao)
                .WithMany()
                .HasForeignKey(t => t.NguoiTaoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TaiLieu>()
                .HasOne(t => t.LoaiTaiLieu)
                .WithMany()
                .HasForeignKey(t => t.LoaiTaiLieuId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}