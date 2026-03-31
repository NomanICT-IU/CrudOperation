using CrudOperation.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrudOperation.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions options) : base(options)
        {
        }

        protected EmployeeDbContext()
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
