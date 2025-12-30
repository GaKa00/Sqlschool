using System;
using System.Collections.Generic;
using ConsoleApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp2.Data;

public partial class SchoolDbContext : DbContext
{
    public SchoolDbContext()
    {
    }

    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Classes> Classes { get; set; }

    public virtual DbSet<Departments> Departments { get; set; }

    public virtual DbSet<Grades> Grades { get; set; }

    public virtual DbSet<Personnel> Personnel { get; set; }

    public virtual DbSet<Students> Students { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-003OC60;Database=SQLSCHOOL;Integrated Security=True;Trust Server Certificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Classes>(entity =>
        {
            entity.HasKey(e => e.class_id).HasName("PK__Classes__FDF4798653213B7E");

            entity.Property(e => e.class_id).ValueGeneratedNever();
            entity.Property(e => e.is_Active).HasDefaultValue(true);
        });

        modelBuilder.Entity<Departments>(entity =>
        {
            entity.HasKey(e => e.department_id).HasName("PK__Departme__C223242298209520");
        });

        modelBuilder.Entity<Grades>(entity =>
        {
            entity.HasKey(e => e.grade_id).HasName("PK__Grades__3A8F732CC60CF8E7");

            entity.Property(e => e.grade_id).ValueGeneratedNever();

            entity.HasOne(d => d._class).WithMany(p => p.Grades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Grades_Classes");

            entity.HasOne(d => d.personnel).WithMany(p => p.Grades).HasConstraintName("GradeSetBy");

            entity.HasOne(d => d.student).WithMany(p => p.Grades).HasConstraintName("StudentGrades");
        });

        modelBuilder.Entity<Personnel>(entity =>
        {
            entity.HasKey(e => e.personnel_id).HasName("PK__Personne__03ADE76D1247B347");

            entity.Property(e => e.personnel_id).ValueGeneratedNever();

            entity.HasOne(d => d._class).WithMany(p => p.Personnel).HasConstraintName("TeachesClass");

            entity.HasOne(d => d.department).WithMany(p => p.Personnel).HasConstraintName("works_In");
        });

        modelBuilder.Entity<Students>(entity =>
        {
            entity.HasKey(e => e.student_id).HasName("PK__Students__2A33069A61196789");

            entity.Property(e => e.student_id).ValueGeneratedNever();

            entity.HasMany(d => d._class).WithMany(p => p.student)
                .UsingEntity<Dictionary<string, object>>(
                    "StudentClasses",
                    r => r.HasOne<Classes>().WithMany()
                        .HasForeignKey("class_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__StudentCl__class__403A8C7D"),
                    l => l.HasOne<Students>().WithMany()
                        .HasForeignKey("student_id")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__StudentCl__stude__3F466844"),
                    j =>
                    {
                        j.HasKey("student_id", "class_id").HasName("PK__StudentC__55EC4102BCE25E1E");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
