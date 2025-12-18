using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SIMS_Project.Models;

namespace SIMS_Project.Data
{
    public class SIMS_ProjectContext : IdentityDbContext
    {
        public SIMS_ProjectContext(DbContextOptions<SIMS_ProjectContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Class> Classes { get; set; }
    }
}