using Microsoft.EntityFrameworkCore;
using MPClassApp.Models;

namespace MPClassApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GSUClass> GSUClasses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GSUClass>().HasData(

                new GSUClass
                {
                    CourseId = 1,
                    Name = "Advanced Operating System",
                    Number = "CPSC-8735",
                    Department = "Computer Science",
                    Credit = 3,
                    Capacity = 20
                },

                new GSUClass
                {
                    CourseId = 2,
                    Name = "Project Management",
                    Number = "CPSC-8820",
                    Department = "Computer Science",
                    Credit = 3,
                    Capacity = 20
                }

            );
        }
    }
}