using Asp.NetCoreCrudDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace Asp.NetCoreCrudDemo.Data
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
            
        }

        public DbSet<Student> Student { get; set; }
    }
}
