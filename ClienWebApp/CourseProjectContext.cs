using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ClienWebApp;

public partial class CourseProjectContext : DbContext
{
    public CourseProjectContext()
    {
    }

    public CourseProjectContext(DbContextOptions<CourseProjectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<RequestsWithUserPhone> RequestsWithUserPhones { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VwRequestsWithUserPhone> VwRequestsWithUserPhones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=CourseProject;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.IdRequest);

            entity.ToTable("Request");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Comment).HasMaxLength(100);
            entity.Property(e => e.Master).HasMaxLength(50);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.TelephoneNumber).HasMaxLength(20);

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("FK_Request_User1");
        });

        modelBuilder.Entity<RequestsWithUserPhone>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("RequestsWithUserPhones");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Comment).HasMaxLength(100);
            entity.Property(e => e.Master).HasMaxLength(50);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserPhone).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole);

            entity.ToTable("Role");

            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);

            entity.ToTable("User");

            entity.Property(e => e.TelephoneNumber).HasMaxLength(20);
            entity.Property(e => e.UserLogin).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);
            entity.Property(e => e.UserPassword).HasMaxLength(50);
            entity.Property(e => e.UserPatronymic).HasMaxLength(50);
            entity.Property(e => e.UserSurname).HasMaxLength(50);

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Role");
        });

        modelBuilder.Entity<VwRequestsWithUserPhone>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_RequestsWithUserPhones");

            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.Comment).HasMaxLength(100);
            entity.Property(e => e.Master).HasMaxLength(50);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserPhone).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
