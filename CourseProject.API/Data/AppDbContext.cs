using CourseProject.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseProject.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Request> Requests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // === USER ===
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("User");
                entity.HasKey(e => e.IdUser);

                entity.Property(e => e.UserLogin).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserPassword).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserSurname).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserPatronymic).HasMaxLength(50);
                entity.Property(e => e.TelephoneNumber).IsRequired().HasMaxLength(12);

                // ✅ Игнорируем вычисляемые свойства
                entity.Ignore(e => e.FullName);

                // Связь с Role
                entity.HasOne(e => e.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(e => e.IdRole)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // === ROLE ===
            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Role");
                entity.HasKey(e => e.IdRole);
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            });

            // === REQUEST ===
            modelBuilder.Entity<Request>(entity =>
            {
                entity.ToTable("Request");
                entity.HasKey(e => e.IdRequest);

                entity.Property(e => e.RequestDate).IsRequired();
                entity.Property(e => e.Address).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CountersNumber).IsRequired();
                entity.Property(e => e.Comment).HasMaxLength(100);
                entity.Property(e => e.Master).HasMaxLength(50);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TelephoneNumber).HasMaxLength(20);

                // Связь с User
                entity.HasOne(e => e.User)
                      .WithMany(u => u.Requests)
                      .HasForeignKey(e => e.IdUser)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}