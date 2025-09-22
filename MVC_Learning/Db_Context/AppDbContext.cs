using Microsoft.EntityFrameworkCore;
using MVC_Learning.Models;

namespace MVC_Learning.Db_Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options) : base(options) { }

        public DbSet<ProductEntity> Products { get; set; }  
    }
}
