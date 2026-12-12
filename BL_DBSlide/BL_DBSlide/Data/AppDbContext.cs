using BL_DBSlide.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;
using System;
using System.Collections.Generic;

namespace BL_DBSlide.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Grade> Grades { get; set; }

    public virtual DbSet<Professor> Professors { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<Student> Students { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.Course_id).HasName("PK_course");
            entity.Property(e => e.Course_id).HasMaxLength(8);
            entity.Property(e => e.Course_name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Course_ects).IsRequired().HasColumnType("decimal(3, 1)");
            entity.HasOne(d => d.Professor).WithMany(p => p.Courses)
                .HasForeignKey(d => d.Professor_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_course_professor");
            modelBuilder.Entity<Course>().HasData(
                new Course { Course_id = "EG1010", Course_name = "Derivatives", Course_ects = 3.0m, Professor_Id = 3 },
                new Course { Course_id = "EG1020", Course_name = "Marketing management", Course_ects = 3.5m, Professor_Id = 2 },
                new Course { Course_id = "EG2110", Course_name = "Marketing engineering", Course_ects = 4.0m, Professor_Id = 1 },
                new Course { Course_id = "EG2120", Course_name = "Financial Management", Course_ects = 4.0m, Professor_Id = 3 },
                new Course { Course_id = "EG2210", Course_name = "Supply chain management et e-business", Course_ects = 2.5m, Professor_Id = 5 }
            );
        });

        modelBuilder.Entity<Grade>(entity =>
        {

            entity.Property(e => e.Grade1).IsRequired().IsFixedLength();
            entity.Property(e => e.Grade1).HasColumnName("Grade");
            entity.Property(e => e.Lower_bound).IsRequired();
            entity.Property(e => e.Upper_bound).IsRequired();
            modelBuilder.Entity<Grade>().HasData(
                new Grade { Grade1 = "IG", Lower_bound = 0, Upper_bound = 7 },
                new Grade { Grade1 = "I", Lower_bound = 8, Upper_bound = 9 },
                new Grade { Grade1 = "F", Lower_bound = 10, Upper_bound = 11 },
                new Grade { Grade1 = "S", Lower_bound = 12, Upper_bound = 13 },
                new Grade { Grade1 = "B", Lower_bound = 14, Upper_bound = 15 },
                new Grade { Grade1 = "TB", Lower_bound = 16, Upper_bound = 17 },
                new Grade { Grade1 = "E", Lower_bound = 18, Upper_bound = 20 }
            );
        });

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.HasKey(e => e.Professor_id).HasName("PK_professor");
            entity.Property(e => e.Professor_name).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Professor_surname).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Professor_office).IsRequired();
            entity.Property(e => e.Professor_email).IsRequired().HasMaxLength(30);
            entity.Property(e => e.Professor_hire_date).IsRequired().HasColumnType("datetime");
            entity.Property(e => e.Professor_wage).IsRequired();
            entity.HasOne(d => d.Section).WithMany(p => p.Professors)
                .HasForeignKey(d => d.Section_Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_professor_section");
            modelBuilder.Entity<Professor>().HasData(
                new Professor { Professor_id = 1, Professor_name = "zidda", Professor_surname = "pietro", Section_Id = 1020, Professor_office = 402, Professor_email = "pzidda", Professor_hire_date = new DateTime(2004, 12, 11), Professor_wage = 1900 },
                new Professor { Professor_id = 2, Professor_name = "decrop", Professor_surname = "alain", Section_Id = 1120, Professor_office = 403, Professor_email = "adecrop", Professor_hire_date = new DateTime(2003, 5, 9), Professor_wage = 1950 },
                new Professor { Professor_id = 3, Professor_name = "giot", Professor_surname = "pierre", Section_Id = 1310, Professor_office = 404, Professor_email = "pgiot", Professor_hire_date = new DateTime(2002, 12, 21), Professor_wage = 2100 },
                new Professor { Professor_id = 4, Professor_name = "lecourt", Professor_surname = "christelle", Section_Id = 1310, Professor_office = 406, Professor_email = "clecourt", Professor_hire_date = new DateTime(2003, 5, 7), Professor_wage = 1750 },
                new Professor { Professor_id = 5, Professor_name = "scheppens", Professor_surname = "georges", Section_Id = 1020, Professor_office = 410, Professor_email = "gscheppens", Professor_hire_date = new DateTime(1986, 10, 9), Professor_wage = 2450 },
                new Professor { Professor_id = 6, Professor_name = "louveaux", Professor_surname = "francois", Section_Id = 1110, Professor_office = 407, Professor_email = "flouveaux", Professor_hire_date = new DateTime(1990, 5, 7), Professor_wage = 2200 }
            );
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Section_Id).HasName("PK_section");
            entity.Property(e => e.Section_Name).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Section>().HasData(
                new Section { Section_Id = 1010, Section_Name = "BSc Management", Delegate_Id = 12 },
                new Section { Section_Id = 1020, Section_Name = "MSc Management", Delegate_Id = 9 },
                new Section { Section_Id = 1110, Section_Name = "BSc Economics", Delegate_Id = 15 },
                new Section { Section_Id = 1120, Section_Name = "MSc Economics", Delegate_Id = 6 },
                new Section { Section_Id = 1310, Section_Name = "BA Sociology", Delegate_Id = 23 },
                new Section { Section_Id = 1320, Section_Name = "MA Sociology", Delegate_Id = 6 }
            );
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.Student_Id).HasName("PK_student");
            entity.Property(e => e.First_Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Last_Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Birth_Date).IsRequired().HasColumnType("datetime");
            entity.Property(e => e.Login).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Year_Result).IsRequired();
            entity.Property(e => e.Course_Id).IsRequired().HasMaxLength(6);
            entity.HasOne(d => d.Section).WithMany(p => p.Students)
                .HasForeignKey(d => d.Section_Id)
                .HasConstraintName("FK_student_section");
            modelBuilder.Entity<Student>().HasData(
                new Student { Student_Id = 1, First_Name = "Georges", Last_Name = "Lucas", Birth_Date = new DateTime(1944, 5, 17, 0, 0, 0), Login = "glucas", Section_Id = 1320, Year_Result = 10, Course_Id = "EG2210" },
                new Student { Student_Id = 2, First_Name = "Clint", Last_Name = "Eastwood", Birth_Date = new DateTime(1930, 5, 31, 0, 0, 0), Login = "ceastwoo", Section_Id = 1010, Year_Result = 4, Course_Id = "EG2210" },
                new Student { Student_Id = 3, First_Name = "Sean", Last_Name = "Connery", Birth_Date = new DateTime(1930, 8, 25, 0, 0, 0), Login = "sconnery", Section_Id = 1020, Year_Result = 12, Course_Id = "EG2110" },
                new Student { Student_Id = 4, First_Name = "Robert", Last_Name = "De Niro", Birth_Date = new DateTime(1943, 8, 17, 0, 0, 0), Login = "rde niro", Section_Id = 1110, Year_Result = 3, Course_Id = "EG2210" },
                new Student { Student_Id = 5, First_Name = "Kevin", Last_Name = "Bacon", Birth_Date = new DateTime(1958, 7, 8, 0, 0, 0), Login = "kbacon", Section_Id = 1120, Year_Result = 16, Course_Id = "0" },
                new Student { Student_Id = 6, First_Name = "Kim", Last_Name = "Basinger", Birth_Date = new DateTime(1953, 12, 8, 0, 0, 0), Login = "kbasinge", Section_Id = 1310, Year_Result = 19, Course_Id = "0" },
                new Student { Student_Id = 7, First_Name = "Johnny", Last_Name = "Depp", Birth_Date = new DateTime(1963, 6, 9, 0, 0, 0), Login = "jdepp", Section_Id = 1110, Year_Result = 11, Course_Id = "EG2210" },
                new Student { Student_Id = 8, First_Name = "Julia", Last_Name = "Roberts", Birth_Date = new DateTime(1967, 10, 28, 0, 0, 0), Login = "jroberts", Section_Id = 1120, Year_Result = 17, Course_Id = "0" },
                new Student { Student_Id = 9, First_Name = "Natalie", Last_Name = "Portman", Birth_Date = new DateTime(1981, 6, 9, 0, 0, 0), Login = "nportman", Section_Id = 1010, Year_Result = 4, Course_Id = "EG2210" },
                new Student { Student_Id = 10, First_Name = "Georges", Last_Name = "Clooney", Birth_Date = new DateTime(1961, 5, 6, 0, 0, 0), Login = "gclooney", Section_Id = 1020, Year_Result = 4, Course_Id = "EG2110" },
                new Student { Student_Id = 11, First_Name = "Andy", Last_Name = "Garcia", Birth_Date = new DateTime(1956, 4, 12, 0, 0, 0), Login = "agarcia", Section_Id = 1110, Year_Result = 19, Course_Id = "0" },
                new Student { Student_Id = 12, First_Name = "Bruce", Last_Name = "Willis", Birth_Date = new DateTime(1955, 3, 19, 0, 0, 0), Login = "bwillis", Section_Id = 1010, Year_Result = 6, Course_Id = "EG2210" },
                new Student { Student_Id = 13, First_Name = "Tom", Last_Name = "Cruise", Birth_Date = new DateTime(1962, 7, 3, 0, 0, 0), Login = "tcruise", Section_Id = 1020, Year_Result = 4, Course_Id = "EG2110" },
                new Student { Student_Id = 14, First_Name = "Reese", Last_Name = "Witherspoon", Birth_Date = new DateTime(1976, 3, 22, 0, 0, 0), Login = "rwithers", Section_Id = 1020, Year_Result = 7, Course_Id = "EG1020" },
                new Student { Student_Id = 15, First_Name = "Sophie", Last_Name = "Marceau", Birth_Date = new DateTime(1966, 11, 17, 0, 0, 0), Login = "smarceau", Section_Id = 1110, Year_Result = 6, Course_Id = "0" },
                new Student { Student_Id = 16, First_Name = "Sarah", Last_Name = "Michelle Gellar", Birth_Date = new DateTime(1977, 4, 14, 0, 0, 0), Login = "smichell", Section_Id = 1020, Year_Result = 7, Course_Id = "EG2110" },
                new Student { Student_Id = 17, First_Name = "Alyssa", Last_Name = "Milano", Birth_Date = new DateTime(1972, 12, 19, 0, 0, 0), Login = "amilano", Section_Id = 1110, Year_Result = 7, Course_Id = "0" },
                new Student { Student_Id = 18, First_Name = "Jennifer", Last_Name = "Garner", Birth_Date = new DateTime(1972, 4, 17, 0, 0, 0), Login = "jgarner", Section_Id = 1120, Year_Result = 18, Course_Id = "0" },
                new Student { Student_Id = 19, First_Name = "Michael J.", Last_Name = "Fox", Birth_Date = new DateTime(1969, 6, 20, 0, 0, 0), Login = "mfox", Section_Id = 1310, Year_Result = 3, Course_Id = "0" },
                new Student { Student_Id = 20, First_Name = "Tom", Last_Name = "Hanks", Birth_Date = new DateTime(1956, 7, 9, 0, 0, 0), Login = "thanks", Section_Id = 1020, Year_Result = 8, Course_Id = "EG2110" },
                new Student { Student_Id = 21, First_Name = "David", Last_Name = "Morse", Birth_Date = new DateTime(1953, 10, 11, 0, 0, 0), Login = "dmorse", Section_Id = 1110, Year_Result = 2, Course_Id = "0" },
                new Student { Student_Id = 22, First_Name = "Sandra", Last_Name = "Bullock", Birth_Date = new DateTime(1964, 7, 26, 0, 0, 0), Login = "sbullock", Section_Id = 1010, Year_Result = 2, Course_Id = "EG1020" },
                new Student { Student_Id = 23, First_Name = "Keanu", Last_Name = "Reeves", Birth_Date = new DateTime(1964, 9, 2, 0, 0, 0), Login = "kreeves", Section_Id = 1020, Year_Result = 10, Course_Id = "EG2210" },
                new Student { Student_Id = 24, First_Name = "Shannen", Last_Name = "Doherty", Birth_Date = new DateTime(1971, 4, 12, 0, 0, 0), Login = "sdoherty", Section_Id = 1320, Year_Result = 2, Course_Id = "EG2120" },
                new Student { Student_Id = 25, First_Name = "Halle", Last_Name = "Berry", Birth_Date = new DateTime(1966, 8, 14, 0, 0, 0), Login = "hberry", Section_Id = 1320, Year_Result = 18, Course_Id = "EG2210" }
            );
        });

    }
}
