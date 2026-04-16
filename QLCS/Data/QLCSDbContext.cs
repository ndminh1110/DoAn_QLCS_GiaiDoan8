using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;

namespace QLCS.Data
{
    public class QLCSDbContext : DbContext
    {
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<TacGia> TacGia { get; set; }
        public DbSet<CaSi> CaSi { get; set; }
        public DbSet<BaiHat> Single { get; set; }
        public DbSet<Album> Album { get; set; }
        public DbSet<AlbumSingle> AlbumSingle { get; set; }
        public DbSet<Show> Show { get; set; }
        public DbSet<ShowCaSi> ShowCaSi { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLCSConnection"].ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== Quan hệ CaSi - Single (bạn đã làm) =====
            modelBuilder.Entity<BaiHat>()
                .HasOne(s => s.CaSi)
                .WithMany(c => c.Singles)
                .HasForeignKey(s => s.CaSiId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BaiHat>()
                .HasOne(s => s.CaSiHoTro)
                .WithMany(c => c.SinglesHoTro)
                .HasForeignKey(s => s.CaSiHoTroId)
                .OnDelete(DeleteBehavior.Restrict);

            // (nếu chưa có thì thêm luôn quan hệ cho rõ)
            modelBuilder.Entity<ShowCaSi>()
                .HasOne(sc => sc.Show)
                .WithMany(s => s.ShowCaSis)
                .HasForeignKey(sc => sc.ShowId);

            modelBuilder.Entity<ShowCaSi>()
                .HasOne(sc => sc.CaSi)
                .WithMany(c => c.ShowCaSis)
                .HasForeignKey(sc => sc.CaSiId);

            // ===== FIX LỖI Ở ĐÂY =====
            modelBuilder.Entity<AlbumSingle>()
                .HasKey(x => new { x.AlbumId, x.BaiHatId });

            modelBuilder.Entity<ShowCaSi>()
                .HasKey(x => new { x.ShowId, x.CaSiId });
        }   
    }
}
