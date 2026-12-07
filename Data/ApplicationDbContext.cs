using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp2.Models;

namespace EmployeeManagerApp2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Employees> Employees { get; set; }
    
    }
} 
