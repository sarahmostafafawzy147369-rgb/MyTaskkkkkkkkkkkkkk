using Microsoft.EntityFrameworkCore;
using MyTasks.Models;
using WebApplication3.Models;

namespace MyTasks.Data
{
    public class MyDbcontext: DbContext
    {
        public MyDbcontext(DbContextOptions<MyDbcontext> options) : base(options) { } 
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }  
        public DbSet<StudentCourse> StudentCourses { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new {sc.Studentid,sc.Courseid });
            modelBuilder.Entity<StudentCourse>()
               .HasOne<Student>(sc=>sc.Student)
               .WithMany(s=>s.StudentCourses)
               .HasForeignKey(sc=>sc.Studentid);
            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(s => s.Courseid);


        }

    }
}
