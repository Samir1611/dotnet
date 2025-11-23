using Microsoft.EntityFrameworkCore;

namespace CodeFirstDemo
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Change server, user, password, database as needed
            optionsBuilder.UseMySql(
                "server=localhost;database=codefirst_samirdemo;user=root;password=;",
                new MySqlServerVersion(new Version(10, 4, 32))
            );
        }
    }
}