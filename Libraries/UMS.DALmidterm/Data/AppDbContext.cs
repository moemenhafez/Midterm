using UMS.DALmidterm.Models;

using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace UMS.DALmidterm.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
            public  DbSet<Students> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Semester> Semesters { get; set; } = null!;
        public DbSet<Registration> Registrations { get; set; } = null!;

    }
    }
