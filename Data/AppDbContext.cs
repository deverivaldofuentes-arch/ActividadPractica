using Microsoft.EntityFrameworkCore;
using Practico1.Models;

namespace Practico1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos => Set<Producto>();
    }
}
