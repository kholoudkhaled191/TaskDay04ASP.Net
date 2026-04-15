using Microsoft.EntityFrameworkCore;
using TaskDay3ASP.Net.Models;

namespace TaskDay3ASP.Net.Data.DbContexts
{
    public class DepDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Department;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
        }
         

        public DbSet<Department> departments { get; set; }
        public DbSet<Student> students { get; set; }
    }
}
