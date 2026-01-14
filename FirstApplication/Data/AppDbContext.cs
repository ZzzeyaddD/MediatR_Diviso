using Microsoft.EntityFrameworkCore;
using FirstApplication.Models;

namespace FirstApplication.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<Todo> Todos => Set<Todo>();

    }
}
