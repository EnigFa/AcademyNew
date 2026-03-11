using Academy.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy.Context;

public class AcademyDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Group> Groups { get; set; }
    public DbSet<Curator> Curators { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Grade> Grades { get; set; }

    public AcademyDbContext(DbContextOptions<AcademyDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<Student>().ToTable("Users");
        modelBuilder.Entity<Student>().Property(s => s.Name).HasDefaultValue("no name");


        modelBuilder.Entity<Group>()
            .HasOne(g => g.Curator)
            .WithMany(c => c.Groups)
            .HasForeignKey(g => g.CuratorId)
            .IsRequired();


        modelBuilder.Entity<Student>()
            .HasOne(s => s.Group)
            .WithMany(g => g.Students)
            .HasForeignKey(s => s.GroupId)
            .IsRequired();

        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Student)
            .WithMany(s => s.Grades)
            .HasForeignKey(g => g.StudentId)
            .OnDelete(DeleteBehavior.ClientSetNull);
        modelBuilder.Entity<Grade>()
            .HasOne(g => g.Subject)
            .WithMany(s => s.Grades)
            .HasForeignKey(g => g.SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull);


        modelBuilder.Entity<Grade>()
            .ToTable("Grades", t => t.HasCheckConstraint("CK_Grade_Value", "[Value] >= 1 AND [Value] <= 12"));
    }
}