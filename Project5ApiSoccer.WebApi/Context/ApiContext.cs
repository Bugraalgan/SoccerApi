using Microsoft.EntityFrameworkCore;
using Project5ApiSoccer.WebApi.Entities;

namespace Project5ApiSoccer.WebApi.Context
{
    public class ApiContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-H54G592\\SQLEXPRESS;Initial Catalog=Project5ApiSoccerDb;Integrated Security=True;TrustServerCertificate=True;"
            );
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
