using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TemperatureControlSystem.Models;

namespace TemperatureControlSystem.Data;

public partial class TempControlDBContext : DbContext
{
    public TempControlDBContext()
    {
    }

    public TempControlDBContext(DbContextOptions<TempControlDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Measurement> Measurements { get; set; }

    public virtual DbSet<Refrigerator> Refrigerators { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=192.168.0.2;Database=TempControlDB;User Id=sa;Password=password;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationId).HasName("PK__Location__E7FEA497D0ECC228");

            entity.Property(e => e.LocationName).HasMaxLength(200);
        });

        modelBuilder.Entity<Measurement>(entity =>
        {
            entity.HasKey(e => e.MeasurementId).HasName("PK__Measurem__85599FB8AF1497F6");

            entity.Property(e => e.MeasurementDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Temperature).HasColumnType("decimal(4, 1)");

            entity.HasOne(d => d.Refrigerator).WithMany(p => p.Measurements)
                .HasForeignKey(d => d.RefrigeratorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Measureme__Refri__46E78A0C");

            entity.HasOne(d => d.User).WithMany(p => p.Measurements)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Measureme__UserI__47DBAE45");
        });

        modelBuilder.Entity<Refrigerator>(entity =>
        {
            entity.HasKey(e => e.RefrigeratorId).HasName("PK__Refriger__A5B499BF6FE3E32A");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.MaxTemp).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.MinTemp).HasColumnType("decimal(4, 1)");
            entity.Property(e => e.RefrigeratorName).HasMaxLength(100);
            entity.Property(e => e.ReminderHours).HasDefaultValue(12);

            entity.HasOne(d => d.Location).WithMany(p => p.Refrigerators)
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Refrigera__Locat__4222D4EF");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A645902FE");

            entity.Property(e => e.RoleDescription).HasMaxLength(200);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CB21E1AD0");

            entity.HasIndex(e => e.UserLogin, "UQ__Users__7F8E8D5E1368B5A9").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UserFullName).HasMaxLength(100);
            entity.Property(e => e.UserLogin).HasMaxLength(50);
            entity.Property(e => e.UserPassword).HasMaxLength(255);
            entity.Property(e => e.UserPosition).HasMaxLength(100);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Users__RoleId__3E52440B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
