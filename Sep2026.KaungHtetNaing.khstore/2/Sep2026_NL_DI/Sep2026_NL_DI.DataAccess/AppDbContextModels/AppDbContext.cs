using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    //public virtual DbSet<TbStudent> TbStudents { get; set; }

    //protected override void OnModelCreating(ModelBuilder modelBuilder)
    //{
    //    modelBuilder.Entity<TbStudent>(entity =>
    //    {
    //        entity.ToTable("tb_student");

    //        entity.Property(e => e.Id).HasColumnName("id");
    //        entity.Property(e => e.StudentName)
    //            .HasMaxLength(50)
    //            .IsUnicode(false)
    //            .HasColumnName("student_name");
    //    });

    //    OnModelCreatingPartial(modelBuilder);
    //}

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
