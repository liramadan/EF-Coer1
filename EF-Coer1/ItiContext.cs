using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Coer1
{
    public class ItiContext : DbContext
    {
        public DbSet<Students> Students { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=ITI_DB;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         
            modelBuilder.Entity<Course>(entity =>
            {
                entity.ToTable("CourseTable");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Title)
                      .IsRequired()
                      .HasMaxLength(100);
            });
        }

    }
}
